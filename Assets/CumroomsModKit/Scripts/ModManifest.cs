using System;

namespace Mods
{
    [Serializable]
    public class ModManifest
    {
        public const int CurrentSchemaVersion = 2;
        public const int CurrentModApiVersion = 1;
        public const string DefaultAssemblyFileName = "ModContent.dll";

        public int schemaVersion;
        public string modId;
        public string modName;
        public string author;
        public string version;
        public string description;
        public int modApiVersion;
        public string targetGameVersion;
        public string unityVersion;
        public string[] platforms;
        public bool hasItems;
        public bool hasCharacters;
        public bool hasLevels;
        public bool hasSexAnimations;
        public bool hasAssembly;
        public string assemblyFileName;
        public string contentBundleName;
    }
}
