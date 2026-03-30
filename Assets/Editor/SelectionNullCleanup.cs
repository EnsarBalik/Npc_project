using UnityEngine;
using UnityEditor;

namespace NpcProject.Editor
{
    /// <summary>
    /// Prevents NullReferenceException / SerializedObjectNotCreatableException in Unity's
    /// GameObjectInspector and TransformInspector when selection contains destroyed (null) objects
    /// (e.g. after exiting Play mode or when objects are destroyed by tools).
    /// </summary>
    [InitializeOnLoad]
    public static class SelectionNullCleanup
    {
        static SelectionNullCleanup()
        {
            EditorApplication.delayCall += CleanOnce;
            EditorApplication.update += OnUpdate;
        }

        private static void CleanOnce()
        {
            RemoveNullsFromSelection();
        }

        private static void OnUpdate()
        {
            RemoveNullsFromSelection();
        }

        /// <summary>
        /// Removes null (destroyed) objects from current selection. Returns true if any were removed.
        /// </summary>
        private static bool RemoveNullsFromSelection()
        {
            Object[] current = Selection.objects;
            if (current == null || current.Length == 0) return false;

            int nullCount = 0;
            for (int i = 0; i < current.Length; i++)
            {
                if (current[i] == null)
                    nullCount++;
            }
            if (nullCount == 0) return false;

            var filtered = new Object[current.Length - nullCount];
            int idx = 0;
            for (int i = 0; i < current.Length; i++)
            {
                if (current[i] != null)
                    filtered[idx++] = current[i];
            }
            Selection.objects = filtered;
            return true;
        }
    }
}
