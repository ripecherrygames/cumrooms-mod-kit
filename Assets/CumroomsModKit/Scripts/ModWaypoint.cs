using UnityEngine;

namespace Mods
{
    // Place anywhere in the level. The game assigns each waypoint to its nearest enemy automatically.
    [AddComponentMenu("Cumrooms Mod Kit/Waypoint")]
    public class ModWaypoint : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.85f, 0f, 1f);
            Gizmos.DrawSphere(transform.position, 0.2f);

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(1f, 0.85f, 0f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.45f, "WAYPOINT");
#endif
        }
    }
}
