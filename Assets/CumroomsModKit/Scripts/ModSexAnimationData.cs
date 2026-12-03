using UnityEngine;

namespace Mods
{
    [CreateAssetMenu(fileName = "ModSexAnimation", menuName = "Cumrooms Mod Kit/Sex Animation", order = 4)]
    public class ModSexAnimationData : ScriptableObject
    {
        [Tooltip("Display name shown in the scene selector UI.")]
        public string animationName;

        [Tooltip("The animation GameObject. Structure: root Animator (single character) OR children [0]=female Animator, [1]=male Animator, [2]=camera parent. Camera parent must always be at child index 2.")]
        public GameObject animationPrefab;

        [Tooltip("Thumbnail shown in the scene selector when hovering.")]
        public Sprite previewSprite;

        [Tooltip("Which character this animation is for.\n\n• Built-in characters: use \"Kar\" or \"Darling\".\n• Custom mod characters: use the exact name of your enemy prefab (e.g. if your prefab is named \"MyMonster\", put \"MyMonster\" here).\n\nThe animation will only appear in the scene selector after the player sprays and clicks that character.")]
        public string compatibleCharacter;

        [Tooltip("Minimum horny level required. 0 = always available.")]
        public int requiredHornyLevel;
    }
}
