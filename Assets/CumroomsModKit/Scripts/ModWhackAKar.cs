using UnityEngine;

namespace Mods
{
    // Place this to mark where a Whack-A-Kar arcade machine will appear.
    // The game spawns the real machine prefab here automatically.
    [AddComponentMenu("Cumrooms Mod Kit/Whack-A-Kar Machine")]
    public class ModWhackAKar : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            // Arcade cabinet footprint
            var center = transform.position + Vector3.up * 0.9f;

            Gizmos.color = new Color(0.6f, 0.2f, 1f, 0.2f);
            Gizmos.matrix = Matrix4x4.TRS(center, transform.rotation, Vector3.one);
            Gizmos.DrawCube(Vector3.zero, new Vector3(0.8f, 1.8f, 0.65f));
            Gizmos.color = new Color(0.6f, 0.2f, 1f, 1f);
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(0.8f, 1.8f, 0.65f));
            Gizmos.matrix = Matrix4x4.identity;

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.6f, 0.2f, 1f, 1f);
            UnityEditor.Handles.Label(center + Vector3.up * 1f, "WHACK-A-KAR");
#endif
        }
    }
}
