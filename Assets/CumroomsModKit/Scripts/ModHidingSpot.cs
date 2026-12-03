using UnityEngine;

namespace Mods
{
    // Marks a hiding spot (locker, cabinet, etc.) in a mod level.
    // The game automatically applies the "Hiding Spot" Unity tag at bootstrap —
    // you do not need to set it manually.
    // IMPORTANT: Add a child GameObject at index [0] inside this object and position it
    // where the player's camera should sit when hidden (e.g. inside the locker looking out).
    [AddComponentMenu("Cumrooms Mod Kit/Hiding Spot")]
    public class ModHidingSpot : MonoBehaviour
    {
        private void OnDrawGizmos()
        {
            var center = transform.position + Vector3.up * 1f;

            Gizmos.color = new Color(0.3f, 0.6f, 1f, 0.15f);
            Gizmos.DrawCube(center, new Vector3(0.8f, 2f, 0.5f));
            Gizmos.color = new Color(0.3f, 0.6f, 1f, 1f);
            Gizmos.DrawWireCube(center, new Vector3(0.8f, 2f, 0.5f));

            if (transform.childCount > 0)
            {
                var camTarget = transform.GetChild(0).position;
                Gizmos.color = new Color(1f, 1f, 0f, 1f);
                Gizmos.DrawSphere(camTarget, 0.05f);
                Gizmos.DrawLine(center, camTarget);
            }

#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.3f, 0.6f, 1f, 1f);
            UnityEditor.Handles.Label(center + Vector3.up * 1.1f, "HIDING SPOT");
#endif
        }
    }
}
