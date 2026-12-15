using UnityEngine;

namespace IKDev.Core.AudioManager
{
    public abstract class AudioClipPlayerBase : MonoBehaviour
    {
        [SerializeField] protected AudioSource _audioSource;
        [SerializeField] protected AudioClipSettings _audioClipSettings;

        public abstract void Play();
        public abstract void Stop();
    }
}