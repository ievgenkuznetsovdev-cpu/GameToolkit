using UnityEngine;

namespace IKDev.Core.AudioManager
{
    public class AudioClipPlayer : AudioClipPlayerBase
    {
        [SerializeField] private string _audioClipName;
        
        public override void Play()
        {
            AudioManager.Instance.PlaySound(_audioClipName, _audioSource, _audioClipSettings);
        }

        public override void Stop()
        {
            AudioManager.Instance.StopSound(_audioClipName);
        }
    }
}