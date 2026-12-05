using System;
using UnityEngine;

namespace Mods
{
    [Serializable]
    public sealed class ModProceduralPropDefinition
    {
        [Tooltip("Stable, lowercase identifier unique within this mod. Use letters, digits, dot, dash or underscore.")]
        public string id;
        [Tooltip("Use exactly one of Prefab and Built In Object Id.")]
        public GameObject prefab;
        public string builtInObjectId;
        [Tooltip("At least one tag is required. Existing base-game levels provide Floor points.")]
        public string[] spawnPointTags = { "Floor" };
        [Min(0.01f)] public float weight = 1f;
        [Min(1)] public int perRunLimit = 1;

        public bool Validate(out string error)
        {
            if (!IsStableId(id))
                error = "Id must contain 1–64 lowercase letters, digits, dots, dashes or underscores.";
            else if ((prefab == null) == string.IsNullOrEmpty(builtInObjectId))
                error = "Assign exactly one prefab or built-in object ID.";
            else if (prefab == null && !IsStableId(builtInObjectId))
                error = "Built-in object ID is invalid.";
            else if (spawnPointTags == null || spawnPointTags.Length == 0 ||
                     Array.Exists(spawnPointTags, string.IsNullOrWhiteSpace))
                error = "Supply at least one non-empty spawn-point tag.";
            else if (float.IsNaN(weight) || float.IsInfinity(weight) || weight <= 0f || perRunLimit <= 0)
                error = "Weight and per-run limit must be positive.";
            else
                error = null;
            return error == null;
        }

        private static bool IsStableId(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length > 64)
                return false;
            foreach (var character in value)
                if (!(character >= 'a' && character <= 'z') && !(character >= '0' && character <= '9') &&
                    character != '.' && character != '-' && character != '_')
                    return false;
            return true;
        }
    }
}
