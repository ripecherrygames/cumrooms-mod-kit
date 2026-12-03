using UnityEngine;
using Cumrooms.ProceduralGeneration;

namespace Mods
{
    [CreateAssetMenu(fileName = "ModLevel", menuName = "Cumrooms Mod Kit/Level", order = 3)]
    public class ModLevelData : ScriptableObject
    {
        public string levelName;
        public string description;
        public Sprite preview;
#if UNITY_EDITOR
        public UnityEditor.SceneAsset scene;
#endif
        public string sceneBundleName;

        [Header("Optional Procedural Rooms")]
        [Tooltip("Validated room prefabs that may be used by procedural levels. Existing scene-only maps can leave this empty.")]
        public RoomTemplate[] proceduralRooms;
    }
}
