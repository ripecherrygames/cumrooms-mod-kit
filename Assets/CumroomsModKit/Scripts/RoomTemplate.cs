using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cumrooms.ProceduralGeneration
{
    public sealed class RoomTemplate : MonoBehaviour
    {
        [Min(0.01f)] public float weight = 1f;
        [Min(0)] public int minimumDepth;
        [Min(0)] public int maximumDepth;
        [Tooltip("Local-space area occupied by this room. Keep door thresholds outside or flush with this box.")]
        public Bounds localBounds = new Bounds(Vector3.zero, new Vector3(10f, 4f, 10f));
        [Tooltip("Use a sampled walkable point instead of the bottom of Local Bounds as this room's gameplay floor anchor.")]
        public bool useExplicitFloorAnchor;
        public Vector3 localFloorAnchor;
        [Tooltip("Bake navigation directly from this room's colliders. Intended for extracted UModeler grid rooms.")]
        public bool usePhysicalGeometryForNavMesh;
        [Tooltip("Local walkable floor samples extracted from authored geometry. When present, runtime NavMesh uses these points.")]
        public List<Vector3> localNavMeshFloorSamples = new List<Vector3>();
        [Min(0.01f), Tooltip("Door sockets are automatically aligned to this local-space grid. Your room kit uses 0.5 unit increments.")]
        public float socketGridSize = 0.5f;

        [Header("Connection rules")]
        [Tooltip("Leave empty to allow every room not listed in the blacklist. When populated, only these room templates may connect.")]
        public List<RoomTemplate> connectionWhitelist = new List<RoomTemplate>();
        [Tooltip("These room templates can never connect to this room. Blacklist takes priority over whitelist.")]
        public List<RoomTemplate> connectionBlacklist = new List<RoomTemplate>();

        [NonSerialized] private RoomTemplate sourceTemplate;

        public RoomTemplate Definition => sourceTemplate != null ? sourceTemplate : this;
        public bool IsFunHall => Definition.name.StartsWith("FunHall", StringComparison.OrdinalIgnoreCase);
        public bool IsFunRoom => Definition.name.StartsWith("FunRoom", StringComparison.OrdinalIgnoreCase);

        public void SetSourceTemplate(RoomTemplate source)
        {
            sourceTemplate = source != null ? source.Definition : null;
        }

        public bool AllowsConnectionTo(RoomTemplate other)
        {
            if (other == null) return false;
            var otherDefinition = other.Definition;
            if (connectionBlacklist != null && connectionBlacklist.Contains(otherDefinition)) return false;
            return connectionWhitelist == null || connectionWhitelist.Count == 0 || connectionWhitelist.Contains(otherDefinition);
        }

        public static bool CanConnect(RoomTemplate first, RoomTemplate second)
        {
            return first != null && second != null &&
                   first.AllowsConnectionTo(second) && second.AllowsConnectionTo(first);
        }

        public bool IsWidthTransitionRoom()
        {
            var hasNormal = false;
            var hasNarrow = false;
            foreach (var socket in GetSockets())
            {
                var group = socket.socketType == null ? string.Empty : socket.socketType.Trim();
                if (string.IsNullOrEmpty(group) || string.Equals(group, "Door", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(group, "Normal", StringComparison.OrdinalIgnoreCase)) hasNormal = true;
                if (string.Equals(group, "Narrow", StringComparison.OrdinalIgnoreCase)) hasNarrow = true;
            }
            return hasNormal && hasNarrow;
        }

        public RoomSocket[] GetSockets()
        {
            return GetComponentsInChildren<RoomSocket>(true);
        }

        public bool IsAllowedAtDepth(int depth)
        {
            return depth >= minimumDepth && (maximumDepth == 0 || depth <= maximumDepth);
        }

        public Bounds GetWorldBounds(Transform roomTransform, float inset = 0f)
        {
            var half = Vector3.Max(Vector3.zero, localBounds.extents - Vector3.one * inset);
            var corners = new List<Vector3>(8);
            for (var x = -1; x <= 1; x += 2)
            for (var y = -1; y <= 1; y += 2)
            for (var z = -1; z <= 1; z += 2)
                corners.Add(roomTransform.TransformPoint(localBounds.center + Vector3.Scale(half, new Vector3(x, y, z))));

            var result = new Bounds(corners[0], Vector3.zero);
            for (var i = 1; i < corners.Count; i++) result.Encapsulate(corners[i]);
            return result;
        }

        public Vector3 GetWorldFloorAnchor(Transform roomTransform)
        {
            return useExplicitFloorAnchor
                ? roomTransform.TransformPoint(localFloorAnchor)
                : roomTransform.TransformPoint(localBounds.center - Vector3.up * localBounds.extents.y);
        }

        private void OnDrawGizmosSelected()
        {
            var old = Gizmos.matrix;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(1f, 0.7f, 0.1f, 0.35f);
            Gizmos.DrawCube(localBounds.center, localBounds.size);
            Gizmos.color = new Color(1f, 0.7f, 0.1f);
            Gizmos.DrawWireCube(localBounds.center, localBounds.size);
            Gizmos.matrix = old;
        }
    }
}
