using System;
using UnityEngine;

namespace Cumrooms.ProceduralGeneration
{
    [AddComponentMenu("Cumrooms/Procedural Generation/Room Decoration Point")]
    public sealed class RoomDecorationPoint : MonoBehaviour
    {
        [Tooltip("Optional group such as Desk, Floor or Wall. Empty accepts only ungrouped decoration entries.")]
        public string group;
        [Range(0f, 1f), Tooltip("Multiplies the profile's global decoration spawn chance for this point.")]
        public float spawnChanceMultiplier = 1f;
        public bool acceptWorkshopProps = true;
        [Tooltip("Tags for Workshop matching. Empty uses Group, or Floor when Group is empty.")]
        public string[] workshopTags;

        internal bool Accepts(string[] tags)
        {
            foreach (var tag in tags)
            {
                if (workshopTags == null || workshopTags.Length == 0)
                {
                    if (string.Equals(tag, string.IsNullOrWhiteSpace(group) ? "Floor" : group.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                        return true;
                    continue;
                }

                foreach (var allowed in workshopTags)
                    if (string.Equals(tag, allowed?.Trim(), StringComparison.OrdinalIgnoreCase))
                        return true;
            }
            return false;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.35f, 0.8f, 0.9f);
            Gizmos.DrawWireSphere(transform.position, 0.18f);
            Gizmos.DrawRay(transform.position, transform.up * 0.45f);
#if UNITY_EDITOR
            UnityEditor.Handles.color = Gizmos.color;
            UnityEditor.Handles.Label(transform.position + transform.up * 0.5f,
                string.IsNullOrWhiteSpace(group) ? "DECOR" : $"DECOR: {group}");
#endif
        }
    }
}
