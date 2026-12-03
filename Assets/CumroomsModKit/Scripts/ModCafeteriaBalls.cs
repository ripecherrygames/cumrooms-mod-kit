using UnityEngine;

namespace Mods
{
    // Parent this component over your ball GameObjects (as children).
    // The game will randomly assign red/green/blue materials and activate a subset at level load.
    // All ball children should start INACTIVE in the scene.
    [AddComponentMenu("Cumrooms Mod Kit/Cafeteria Balls")]
    public class ModCafeteriaBalls : MonoBehaviour
    {
        [Tooltip("Force a specific number of balls to activate (0 = auto: 5 to all available).")]
        public int countOverride = 0;

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.3f, 0.5f, 1f, 1f);
            Gizmos.DrawSphere(transform.position, 0.35f);
#if UNITY_EDITOR
            UnityEditor.Handles.color = new Color(0.3f, 0.5f, 1f, 1f);
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.6f,
                $"CAFETERIA BALLS  ({transform.childCount} balls)");
#endif
        }
    }
}
