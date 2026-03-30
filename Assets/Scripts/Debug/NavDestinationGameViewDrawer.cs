using UnityEngine;
using UnityEngine.AI;
using NpcProject.AI;

namespace NpcProject.Debug
{
    /// <summary>
    /// Draws current destination (yellow) and next/pending destination (green) in Game view during Play.
    /// Add to the same GameObject as NavAgentWrapper. Uses OnGUI so it shows in-game without enabling Gizmos.
    /// </summary>
    [RequireComponent(typeof(NavAgentWrapper))]
    public class NavDestinationGameViewDrawer : MonoBehaviour
    {
        [Header("Display")]
        [SerializeField] private bool showInGameView = true;
        [SerializeField] private float markerSize = 20f;
        [Tooltip("Draw a marker on the NPC so you can confirm the script is running.")]
        [SerializeField] private bool drawNpcMarker = true;

        private NavAgentWrapper _navWrapper;
        private Texture2D _texCyan;
        private Texture2D _texYellow;
        private Texture2D _texGreen;

        private void Awake()
        {
            _navWrapper = GetComponent<NavAgentWrapper>();
        }

        private Texture2D GetColorTex(ref Texture2D cache, Color color)
        {
            if (cache == null)
            {
                cache = new Texture2D(1, 1);
                cache.hideFlags = HideFlags.HideAndDontSave;
                cache.SetPixel(0, 0, color);
                cache.Apply();
            }
            return cache;
        }

        private void OnGUI()
        {
            if (!showInGameView || _navWrapper == null) return;

            Camera cam = Camera.main != null ? Camera.main : Camera.current;
            if (cam == null) return;

            Vector3 npcScreen = cam.WorldToScreenPoint(transform.position);
            if (npcScreen.z <= 0f) return;

            float npcY = Screen.height - npcScreen.y;
            if (drawNpcMarker)
                DrawMarker(npcY, npcScreen.x, markerSize * 0.6f, Color.cyan);

            if (_navWrapper.HasPath && _navWrapper.Agent != null)
            {
                Vector3 destWorld = _navWrapper.Agent.destination;
                Vector3 destScreen = cam.WorldToScreenPoint(destWorld);
                if (destScreen.z > 0f)
                    DrawMarker(Screen.height - destScreen.y, destScreen.x, markerSize, Color.yellow);
            }

            if (_navWrapper.PendingDestination.HasValue)
            {
                Vector3 pendingWorld = _navWrapper.PendingDestination.Value;
                Vector3 pendingScreen = cam.WorldToScreenPoint(pendingWorld);
                if (pendingScreen.z > 0f)
                    DrawMarker(Screen.height - pendingScreen.y, pendingScreen.x, markerSize, Color.green);
            }
        }

        private void DrawMarker(float centerY, float centerX, float size, Color color)
        {
            float half = size * 0.5f;
            Rect r = new Rect(centerX - half, centerY - half, size, size);
            Texture2D tex = null;
            if (color == Color.cyan) tex = GetColorTex(ref _texCyan, color);
            else if (color == Color.yellow) tex = GetColorTex(ref _texYellow, color);
            else if (color == Color.green) tex = GetColorTex(ref _texGreen, color);
            else return;
            if (tex == null) return;
            GUIStyle style = new GUIStyle(GUI.skin.box);
            style.normal.background = tex;
            style.border = new RectOffset(1, 1, 1, 1);
            GUI.Box(r, "", style);
        }
    }
}
