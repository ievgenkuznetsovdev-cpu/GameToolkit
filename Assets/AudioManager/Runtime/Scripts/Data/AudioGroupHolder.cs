using System.Collections.Generic;
using UnityEngine;

namespace IKDev.Core.AudioManager
{
    [CreateAssetMenu(fileName = "AudioGroup", menuName = "IKDev/AudioGroup")]
    public class AudioGroupHolder : ScriptableObject
    {
        [SerializeField] private List<AudioClipData> _audioClips = new List<AudioClipData>();
        
        public List<AudioClipData> AudioClips => _audioClips;
    }
}