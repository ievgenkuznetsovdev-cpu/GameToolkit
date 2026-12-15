using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace IKDev.Core.AudioManager
{
    [Serializable]
    public sealed class AudioClipSettings
    {
        [SerializeField] private bool _loop;
        [SerializeField] private bool _randomPitch;
        [SerializeField] private float _pitchVariance;
        
        public bool Loop => _loop;
        public bool RandomPitch => _randomPitch;
        public float PitchVariance => _pitchVariance;

        public float GetPitch()
        {
            if (_randomPitch)
                return (1f + Random.Range(-_pitchVariance, _pitchVariance));
            return 1f;
        }
    }
}