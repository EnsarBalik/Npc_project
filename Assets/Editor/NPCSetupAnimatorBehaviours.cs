using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using NpcProject.Combat;

namespace NpcProject.Editor
{
    public static class NPCSetupAnimatorBehaviours
    {
        private const string NpcAnimatorPath = "Assets/Animator/NPCAnimator.controller";

        [MenuItem("NPC/Setup NPC Animator (Add Melee + Ranged SMBs)")]
        public static void SetupNPCAnimator()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(NpcAnimatorPath);
            if (controller == null)
            {
                UnityEngine.Debug.LogWarning("NPC Animator not found at " + NpcAnimatorPath);
                return;
            }

            bool changed = false;
            AnimatorState meleeState = FindStateByName(controller.layers[0].stateMachine, "LightCombo01");
            if (meleeState != null && !HasBehaviour<MeleeAttackStateBehaviour>(meleeState))
            {
                if (controller.AddEffectiveStateMachineBehaviour<MeleeAttackStateBehaviour>(meleeState, 0) != null)
                {
                    changed = true;
                    UnityEngine.Debug.Log("MeleeAttackStateBehaviour added to LightCombo01.");
                }
            }

            AnimatorState rangedState = FindStateByName(controller.layers[0].stateMachine, "RangedShot");
            if (rangedState != null && !HasBehaviour<RangedAttackStateBehaviour>(rangedState))
            {
                if (controller.AddEffectiveStateMachineBehaviour<RangedAttackStateBehaviour>(rangedState, 0) != null)
                {
                    changed = true;
                    UnityEngine.Debug.Log("RangedAttackStateBehaviour added to RangedShot.");
                }
            }

            if (changed)
            {
                EditorUtility.SetDirty(controller);
                AssetDatabase.SaveAssets();
            }
        }

        private static bool HasBehaviour<T>(AnimatorState state) where T : StateMachineBehaviour
        {
            foreach (var b in state.behaviours)
                if (b is T) return true;
            return false;
        }

        private static AnimatorState FindStateByName(AnimatorStateMachine sm, string name)
        {
            foreach (var child in sm.states)
                if (child.state.name == name)
                    return child.state;
            foreach (var childSm in sm.stateMachines)
            {
                var found = FindStateByName(childSm.stateMachine, name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
