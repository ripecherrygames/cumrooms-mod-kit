using UnityEngine;

namespace Mods
{
    // Place this to mark where a bear trap will appear.
    // The game spawns the real bear trap prefab here. The difficulty system controls
    // how many traps are active — you do not need to worry about that.
    [AddComponentMenu("Cumrooms Mod Kit/Bear Trap")]
    public class ModBeartrap : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.6f, 0.1f, 0.1f, 0.2f);
            Gizmos.DrawSphere(transform.position, 0.3f);
            Gizmos.color = new Color(0.6f, 0.1f, 0.1f, 1f);

            // Draw a flat disc approximation with crossed lines
            var center = transform.position;
            Gizmos.DrawWireSphere(center, 0.3f);
            Gizmos.DrawLine(center + transform.right * -0.3f, center + transform.right * 0.3f);
            Gizmos.DrawLine(center + transform.forward * -0.3f, center + transform.forward * 0.3f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.6f, 0.1f, 0.1f, 1f);
            UnityEditor.Handles.Label(center + Vector3.up * 0.4f, "BEAR TRAP");
#endif
        }
    }
}
