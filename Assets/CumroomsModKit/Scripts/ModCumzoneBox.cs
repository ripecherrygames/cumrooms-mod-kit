using UnityEngine;

namespace Mods
{
    // Marks a position where a sex-scene interaction zone will be placed.
    // The game instantiates a cumzone box prefab at each marker you place.
    [AddComponentMenu("Cumrooms Mod Kit/Cumzone Box")]
    public class ModCumzoneBox : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            var size   = new Vector3(0.94f, 0.39f, 0.79f);
            var center = transform.position + Vector3.up * (size.y * 0.5f);
            Gizmos.color = new Color(1f, 0.2f, 0.5f, 0.2f);
            Gizmos.DrawCube(center, size);
            Gizmos.color = new Color(1f, 0.2f, 0.5f, 1f);
            Gizmos.DrawWireCube(center, size);
#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(1f, 0.2f, 0.5f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.5f, "CUMZONE");
#endif
        }
    }
}
