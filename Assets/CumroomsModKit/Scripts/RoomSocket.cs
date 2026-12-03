using UnityEngine;

namespace Cumrooms.ProceduralGeneration
{
    public sealed class RoomSocket : MonoBehaviour
    {
        public enum AlignmentMode
        {
            AutomaticGrid,
            ManualJambGuides
        }

        [Tooltip("Connection group for this specific opening. Only openings with the same group connect. Example: Normal or Narrow.")]
        public string socketType = "Door";

        [Tooltip("Optional prefab placed on this socket when it remains unused.")]
        public GameObject capPrefab;

        [Header("Opening alignment")]
        [Tooltip("Automatic Grid needs only this socket placed roughly in the opening. Manual Jamb Guides is for non-modular geometry.")]
        public AlignmentMode alignmentMode;
        [Tooltip("Optional guides placed on the left and right edges of the wall opening. When assigned, their midpoint is the exact connection point.")]
        public Transform leftJamb;
        public Transform rightJamb;

        [Min(0.01f), Tooltip("Used for the Scene-view opening preview when jamb guides are not assigned.")]
        public float previewWidth = 1.5f;
        [Min(0.01f)] public float previewHeight = 2.2f;

        [HideInInspector] public bool connected;

        public bool HasJambGuides => alignmentMode == AlignmentMode.ManualJambGuides && leftJamb != null && rightJamb != null;
        public float ConnectionWidth => HasJambGuides
            ? Vector3.Distance(leftJamb.position, rightJamb.position)
            : previewWidth;
        public Vector3 ConnectionPosition => HasJambGuides
            ? (leftJamb.position + rightJamb.position) * 0.5f
            : GetAutomaticPosition();

        public Quaternion ConnectionRotation
        {
            get
            {
                if (!HasJambGuides) return GetAutomaticRotation();
                var right = (rightJamb.position - leftJamb.position).normalized;
                if (right.sqrMagnitude < 0.9f) return transform.rotation;
                var forward = Vector3.Cross(right, transform.up).normalized;
                if (Vector3.Dot(forward, transform.forward) < 0f) forward = -forward;
                return Quaternion.LookRotation(forward, transform.up);
            }
        }

        private RoomTemplate GetRoom()
        {
            return GetComponentInParent<RoomTemplate>();
        }

        private Vector3 GetAutomaticPosition()
        {
            var room = GetRoom();
            if (room == null || room.socketGridSize <= 0f) return transform.position;
            var local = room.transform.InverseTransformPoint(transform.position);
            var grid = room.socketGridSize;
            local.x = Mathf.Round(local.x / grid) * grid;
            local.y = Mathf.Round(local.y / grid) * grid;
            local.z = Mathf.Round(local.z / grid) * grid;
            return room.transform.TransformPoint(local);
        }

        private Quaternion GetAutomaticRotation()
        {
            var room = GetRoom();
            if (room == null) return transform.rotation;
            var localForward = room.transform.InverseTransformDirection(transform.forward);
            var cardinal = Mathf.Abs(localForward.x) > Mathf.Abs(localForward.z)
                ? new Vector3(Mathf.Sign(localForward.x), 0f, 0f)
                : new Vector3(0f, 0f, Mathf.Sign(localForward.z));
            return room.transform.rotation * Quaternion.LookRotation(cardinal, Vector3.up);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = connected ? Color.green : new Color(0.1f, 0.8f, 1f);
            var position = ConnectionPosition;
            var rotation = ConnectionRotation;
            var right = rotation * Vector3.right;
            var up = rotation * Vector3.up;
            var forward = rotation * Vector3.forward;
            var width = ConnectionWidth;
            Gizmos.DrawSphere(position, 0.12f);
            Gizmos.DrawRay(position, forward * 0.8f);
            Gizmos.DrawLine(position - right * width * 0.5f, position + right * width * 0.5f);
            Gizmos.DrawLine(position - right * width * 0.5f, position - right * width * 0.5f + up * previewHeight);
            Gizmos.DrawLine(position + right * width * 0.5f, position + right * width * 0.5f + up * previewHeight);
            Gizmos.DrawLine(position - right * width * 0.5f + up * previewHeight, position + right * width * 0.5f + up * previewHeight);
        }
    }
}
