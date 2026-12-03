using UnityEngine;

namespace Mods
{
    // Place one in your level scene — marks where the exit hatch spawns.
    [AddComponentMenu("Cumrooms Mod Kit/Exit Spawn")]
    public class ModExitSpawn : MonoBehaviour
    {
        [Tooltip("If true, the player needs to find a ladder item before escaping.")]
        public bool requiresLadder = true;

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.6f, 1f, 1f);
            Gizmos.DrawCube(transform.position, new Vector3(0.6f, 0.4f, 0.6f));
            Gizmos.DrawRay(transform.position, Vector3.up * 1f);
#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.2f, 0.6f, 1f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.8f,
                requiresLadder ? "EXIT  (needs ladder)" : "EXIT");
#endif
        }
    }
}
