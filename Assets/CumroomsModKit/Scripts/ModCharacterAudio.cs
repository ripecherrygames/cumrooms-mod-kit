using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mods
{
    [AddComponentMenu("Cumrooms Mod Kit/Character Audio")]
    public class ModCharacterAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private List<Sound> sounds = new List<Sound>();

        // Called by Animator events — method name must stay "KarPlayAudio" to match game animation data.
        public void KarPlayAudio(string audioName)
        {
            if (audioSource == null)
            {
                Debug.LogWarning($"[ModCharacterAudio] '{name}': AudioSource is not assigned. Assign it in the Inspector.", this);
                return;
            }
            foreach (var s in sounds.Where(s => s.id == audioName))
                audioSource.PlayOneShot(s.clip);
        }

        [Serializable]
        public class Sound
        {
            public string id;
            public AudioClip clip;
        }
    }
}
