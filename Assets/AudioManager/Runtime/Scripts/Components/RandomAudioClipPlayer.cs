using System.Collections.Generic;
using UnityEngine;

namespace IKDev.Core.AudioManager
{
    public class RandomAudioClipPlayer : AudioClipPlayerBase
    {
        [SerializeField] private List<string> _audioClipNames;
        [SerializeField] private bool _useRoundRobin = false;
        private int _activeClipIndex = -1;
        
        public override void Play()
        {
            _activeClipIndex = _useRoundRobin ? 
                (++_activeClipIndex) % _audioClipNames.Count :
                Random.Range(0, _audioClipNames.Count);
            
            AudioManager.Instance.PlaySound(_audioClipNames[_activeClipIndex], _audioSource, _audioClipSettings);
        }

        public override void Stop()
        {
            AudioManager.Instance.StopSound(_audioClipNames[_activeClipIndex]);
        }
    }
}