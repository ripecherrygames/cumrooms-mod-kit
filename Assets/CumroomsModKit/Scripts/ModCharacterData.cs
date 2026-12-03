using UnityEngine;

namespace Mods
{
    [CreateAssetMenu(fileName = "ModCharacter", menuName = "Cumrooms Mod Kit/Character", order = 2)]
    public class ModCharacterData : ScriptableObject
    {
        public string characterName;
        public string description;
        public Sprite characterImage;
        public Sprite characterImageInactive;
        public int price;
        public bool fetishCharacter;
        public GameObject characterPrefab;
    }
}
