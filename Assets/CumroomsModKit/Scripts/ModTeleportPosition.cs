using UnityEngine;

namespace Mods
{
    // Marks a position the player can be teleported to when using Escape Pills.
    // Place as many as you like — the pill always teleports to the farthest one from the player.
    [AddComponentMenu("Cumrooms Mod Kit/Teleport Position")]
    public class ModTeleportPosition : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.6f, 0.1f, 1f, 1f);
            Gizmos.DrawWireSphere(transform.position, 0.4f);
            Gizmos.color = new Color(0.6f, 0.1f, 1f, 0.2f);
            Gizmos.DrawSphere(transform.position, 0.4f);
            Gizmos.color = new Color(0.6f, 0.1f, 1f, 1f);
            Gizmos.DrawRay(transform.position, transform.forward * 0.8f);
#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.6f, 0.1f, 1f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.6f, "TELEPORT POS");
#endif
        }
    }
}
