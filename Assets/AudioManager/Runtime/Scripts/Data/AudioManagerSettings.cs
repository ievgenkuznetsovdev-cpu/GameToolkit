using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace IKDev.Core.AudioManager
{
    [CreateAssetMenu(fileName = "AudioManagerSettings", menuName = "IKDev/AudioManagerSettings")]
    public sealed class AudioManagerSettings : ScriptableObject
    {
        [SerializeField] private List<AudioPlayerConfig> _audioPlayerConfigs = new List<AudioPlayerConfig>();
        public List<AudioPlayerConfig> AudioPlayerConfigs => _audioPlayerConfigs;
  
        [Serializable]
        public sealed class AudioPlayerConfig
        {
            [SerializeField] private AudioType _audioType;
            [SerializeField] private int _defaultSources;
            [SerializeField] private AudioMixerGroup _audioMixerGroup;
            
            public AudioType AudioType => _audioType;
            public AudioMixerGroup AudioMixerGroup => _audioMixerGroup;
            public int DefaultSources => _defaultSources;
        }
    }
}