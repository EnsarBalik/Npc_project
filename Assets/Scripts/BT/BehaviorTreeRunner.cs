using System.Collections.Generic;
using System.Text;
using NpcProject.AI;
using NpcProject.Combat;
using NpcProject.Data;
using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Runs a behavior tree at a configurable tick rate. Holds blackboard, context, and root node.
    /// </summary>
    public class BehaviorTreeRunner : MonoBehaviour
    {
        [SerializeField, Min(0.02f), Tooltip("Seconds between tree ticks")]
        private float tickInterval = 0.2f;

        [SerializeField]
        private bool runOnStart = true;

        [SerializeField, Tooltip("Show current BT node path and last result on screen")]
        private bool showDebugOverlay = false;

        [SerializeField, Tooltip("If true and no tree set, build full NPC tree (Patrol/Chase/Combat). Requires NavAgentWrapper and NavMeshAgent on this GameObject; otherwise Last Result will be Failure.")]
        private bool useNPCTree = false;

        [SerializeField, Tooltip("Archetype for tuning (perception, locomotion, combat). Null = defaults.")]
        private EnemyArchetype archetype;

        public EnemyArchetype Archetype => archetype;

        private BTNode _root;
        private Blackboard _blackboard;
        private BTContext _context;
        private float _nextTickTime;
        private bool _running;

        public Blackboard Blackboard => _blackboard ??= new Blackboard();
        public BTContext Context => _context;
        public BTNode Root => _root;
        public float TickInterval => tickInterval;
        public bool ShowDebugOverlay { get => showDebugOverlay; set => showDebugOverlay = value; }

        /// <summary>
        /// Assign the root node of the tree. Call from Awake or before first tick.
        /// </summary>
        public void SetTree(BTNode root)
        {
            _root = root;
        }

        /// <summary>
        /// Build and set a minimal sample tree (Sequence of log nodes) for validation.
        /// Note: This is only called when useNPCTree=false and no archetype is set. For production NPCs, always use useNPCTree=true.
        /// </summary>
        public void SetSampleTree()
        {
            // Sample tree disabled to reduce console spam. For testing, uncomment below:
            // var logA = new LogNode("Leaf A");
            // var logB = new LogNode("Leaf B");
            // var logC = new LogNode("Leaf C");
            // var seq = new Sequence(new List<BTNode> { logA, logB, logC });
            // SetTree(seq);
            
            // Empty tree for now (no logs)
            SetTree(null);
        }

        private void Start()
        {
            var vision = GetComponent<VisionSensor>();
            var nav = GetComponent<NavAgentWrapper>();
            var animator = GetComponent<Animator>();
            var meleeSignaller = GetComponent<MeleeAttackSignaller>();
            var rangedSignaller = GetComponent<RangedAttackSignaller>();
            _context = new BTContext(Blackboard, transform, vision, nav, animator, meleeSignaller, rangedSignaller);

            if (archetype != null && archetype.Perception != null && vision != null)
                vision.ApplyTuning(archetype.Perception);

            var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null && archetype != null && archetype.Combat != null)
            {
                float maxMeleeRange = archetype.Combat.MaxMeleeRange;
                float maxStop = maxMeleeRange * 0.5f;
                if (agent.stoppingDistance > maxStop)
                    agent.stoppingDistance = Mathf.Max(0f, maxStop);
            }

            if (_root == null && runOnStart)
            {
                if (useNPCTree)
                {
                    if (nav == null)
                        UnityEngine.Debug.LogWarning("[BehaviorTreeRunner] useNPCTree is true but this GameObject has no NavAgentWrapper. Add NavAgentWrapper (and NavMeshAgent) so Patrol and movement nodes can run. Last Result will be Failure until then.", this);
                    NPCBehaviorTreeBuilder.SetNPCTree(this, archetype);
                }
                else
                    SetSampleTree();
                if (_root != null)
                    _root.OnEnter(_context);
            }
            else if (_root != null)
                _root.OnEnter(_context);

            _nextTickTime = Time.time;
            _running = _root != null;
        }

        private void Update()
        {
            if (!_running || _root == null) return;
            if (Time.time < _nextTickTime) return;

            _nextTickTime = Time.time + tickInterval;
            NodeState result = _root.Run(_context);
            _context.LastResult = result;

            if (result != NodeState.Running)
            {
                _root.OnExit(_context);
                _root.OnEnter(_context);
            }
        }

        /// <summary>
        /// In melee range and not attacking: keep agent stopped so NPC stands and attacks.
        /// When player moves away we're out of range so this doesn't run; Chase will MoveTo and NPC follows.
        /// When RecognitionStand is active: force stop every frame so no other logic (e.g. stale patrol) moves the NPC.
        /// </summary>
        private void LateUpdate()
        {
            if (_context?.NavAgentWrapper == null) return;

            // During recognition stand, always stop every frame so we never "choose to go somewhere"
            IReadOnlyList<BTNode> path = _context.GetLastRunningPath();
            if (path != null)
            {
                for (int i = 0; i < path.Count; i++)
                {
                    if (path[i] is RecognitionStandAction)
                    {
                        _context.NavAgentWrapper.Stop();
                        return;
                    }
                }
            }

            if (!_context.Blackboard.TryGet<Transform>(out var target) || target == null) return;

            float maxMeleeRange = (archetype != null && archetype.Combat != null)
                ? archetype.Combat.MaxMeleeRange
                : 2f;
            Vector3 toTarget = target.position - _context.AgentTransform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > maxMeleeRange * maxMeleeRange) return;

            bool attacking = _context.MeleeAttackSignaller != null && _context.MeleeAttackSignaller.InProgress;
            if (!attacking)
                _context.NavAgentWrapper.Stop();
        }

        public void StopTree()
        {
            _running = false;
            _root?.OnExit(_context);
        }

        public void StartTree()
        {
            _running = true;
            _nextTickTime = Time.time;
            _root?.OnEnter(_context);
        }

        private void OnGUI()
        {
            if (!showDebugOverlay || _context == null) return;

            var sb = new StringBuilder();
            sb.AppendLine("BT Debug");
            sb.AppendLine($"Last result: {_context.LastResult}");
            if (_context.LastResult == NodeState.Failure && _context.LastFailedNode != null)
                sb.AppendLine($"Last failed: {_context.LastFailedNode.GetDebugName()}");

            IReadOnlyList<BTNode> path = _context.GetLastRunningPath();
            if (path != null && path.Count > 0)
            {
                sb.AppendLine("Current path:");
                for (int i = 0; i < path.Count; i++)
                    sb.AppendLine($"  [{i}] {path[i].GetDebugName()}");
            }

            if (_context.Animator != null && _context.Animator.layerCount > 0)
            {
                var stateInfo = _context.Animator.GetCurrentAnimatorStateInfo(0);
                var clipInfo = _context.Animator.GetCurrentAnimatorClipInfo(0);
                string clipName = clipInfo != null && clipInfo.Length > 0 ? clipInfo[0].clip?.name : "—";
                sb.AppendLine($"Anim: {clipName}");
            }

            if (_context.Blackboard.TryGet<Transform>(out var target) && target != null)
            {
                Vector3 toTarget = target.position - _context.AgentTransform.position;
                toTarget.y = 0f;
                float dist = toTarget.magnitude;
                sb.AppendLine($"Dist to target: {dist:F1}m");
            }

            if (_context.Blackboard.TryGet<CombatCooldowns>(out var cooldowns) && cooldowns != null)
            {
                float now = Time.time;
                float meleeLeft = Mathf.Max(0f, cooldowns.MeleeNextReadyTime - now);
                float rangedLeft = Mathf.Max(0f, cooldowns.RangedNextReadyTime - now);
                sb.AppendLine($"Melee CD: {(meleeLeft > 0 ? meleeLeft.ToString("F1") : "ready")}s");
                sb.AppendLine($"Ranged CD: {(rangedLeft > 0 ? rangedLeft.ToString("F1") : "ready")}s");
            }

            if (_context.Blackboard.TryGet<NpcProject.Perception.AlertnessState>(out var alertness) && alertness != null)
            {
                string level = alertness.Alertness < 0.2f ? "Calm" : (alertness.Alertness < 0.6f ? "Suspicious" : "Alert");
                sb.AppendLine($"Alertness: {alertness.Alertness:F2} ({level})");
                sb.AppendLine($"Time since seen: {alertness.TimeSinceLastSeen:F1}s");
            }

            if (_context.Blackboard.TryGet<NpcProject.IK.LookAtOverride>(out var lookOver) && lookOver != null && lookOver.Active)
                sb.AppendLine("Look: override (search/ambient)");

            float w = 340f;
            float h = 260f;
            GUI.Box(new Rect(10f, 10f, w, h), "");
            GUI.Label(new Rect(14f, 14f, w - 8f, h - 8f), sb.ToString());
        }
    }
}
