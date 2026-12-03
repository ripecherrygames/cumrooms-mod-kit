using UnityEngine;

namespace Mods
{
    // Attach to your hand prefab to expose assets to your ModItemScript.
    // Fill the fields in the Inspector, then read them in your script via GetReferences().
    public class ModItemReferences : MonoBehaviour
    {
        [Header("Audio")]
        public AudioClip equipSound;
        public AudioClip useSound;
        public AudioClip secondarySound;
        public AudioClip[] extraSounds;

        [Header("Other References")]
        public GameObject[] objects;
        public Transform[] points;
        public Animator animator;
        public ParticleSystem particles;
        public new Light light;
    }
}
