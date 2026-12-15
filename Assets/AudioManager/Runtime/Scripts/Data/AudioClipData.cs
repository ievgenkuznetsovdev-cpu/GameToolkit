using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace IKDev.Core.AudioManager
{
    [Serializable]
    public sealed class AudioClipData
    {
        [SerializeField] private string _audioClipName;
        [SerializeField] private AudioClip _audioClip;
        [SerializeField] private AssetReference _audioClipReference;
        [SerializeField] private AudioType _audioType;
        [SerializeField] private AudioClipSettings _settings;

        public string AudioClipName => _audioClipName;
        public AudioClip AudioClip => _audioClip;
        public AssetReference AudioClipReference => _audioClipReference;
        public AudioType AudioType => _audioType;
        public AudioClipSettings Settings => _settings;
    }
}