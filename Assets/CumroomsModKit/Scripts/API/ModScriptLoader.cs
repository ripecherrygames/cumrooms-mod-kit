using System;
using System.Reflection;
using UnityEngine;

namespace Mods
{
    // Internal — used automatically by the build system. Do not add this manually.
    [AddComponentMenu("")]
    public class ModScriptLoader : MonoBehaviour
    {
        [HideInInspector] public string scriptTypeName;
        [HideInInspector] public string serializedData;
        [HideInInspector] public string[] objectRefFieldNames;
        [HideInInspector] public UnityEngine.Object[] objectRefs;

        private void Awake()
        {
            if (string.IsNullOrWhiteSpace(scriptTypeName)) return;

            var type = FindType(scriptTypeName);
            if (type == null)
            {
                Debug.LogWarning($"[ModScriptLoader] Type '{scriptTypeName}' not found in any loaded assembly.");
                return;
            }

            var comp = gameObject.AddComponent(type);

            if (!string.IsNullOrEmpty(serializedData))
                JsonUtility.FromJsonOverwrite(serializedData, comp);

            if (objectRefFieldNames != null && objectRefs != null)
            {
                for (int i = 0; i < objectRefFieldNames.Length && i < objectRefs.Length; i++)
                {
                    var field = type.GetField(objectRefFieldNames[i],
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    field?.SetValue(comp, objectRefs[i]);
                }
            }

            Destroy(this);
        }

        private static Type FindType(string typeName)
        {
            var className = typeName.Contains(",") ? typeName.Split(',')[0].Trim() : typeName.Trim();
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var t = asm.GetType(className);
                if (t != null) return t;
            }
            return null;
        }
    }
}
