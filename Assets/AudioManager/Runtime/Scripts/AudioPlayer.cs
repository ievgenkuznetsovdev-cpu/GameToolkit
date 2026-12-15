using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace IKDev.Core.AudioManager
{
    public class AudioPlayer : MonoBehaviour
    {
        private AudioMixerGroup _audioMixerGroup;
        private float _volume = 1f;
        private List<AudioSource> _audioSources;
        private int _currentAudioSourceIndex;
        private List<string> _audioClipNames;

        public void Initialize(int audioSourcesCount = 0, AudioMixerGroup audioMixerGroup = null)
        {
            _audioSources = new List<AudioSource>();
            _audioClipNames = new List<string>();
            _audioMixerGroup = audioMixerGroup;
            for (var i = 0; i < audioSourcesCount; i++)
            {
                var audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.outputAudioMixerGroup = _audioMixerGroup;
                _audioSources.Add(audioSource);
                _audioClipNames.Add(string.Empty);
            }
        }

        public void SetVolume(float volume)
        {
            _volume = volume;
            foreach (var source in _audioSources)
            {
                source.volume = _volume;
            }
        }

        public void PlaySound(string clipName, AudioClip audioClip, AudioClipSettings settings, AudioSource audioSource = null)
        {
            AudioSource activeAudioSource;
            if (audioSource != null)
            {
                activeAudioSource = audioSource;
            }
            else if (_audioSources.Count > 0)
            {
               activeAudioSource = _audioSources[_currentAudioSourceIndex];
               _audioClipNames[_currentAudioSourceIndex] = clipName;
               _currentAudioSourceIndex++;
            }
            else
            {
                Debug.LogError("Trying to play an audio clip but there are no audio sources.");
                return;
            }

            activeAudioSource.loop = settings.Loop;
            activeAudioSource.pitch = settings.GetPitch();
            activeAudioSource.clip = audioClip;
            activeAudioSource.Play();

            if (_currentAudioSourceIndex >= _audioClipNames.Count)
                _currentAudioSourceIndex = 0;
        }

        public void StopSound(string audioName)
        {
            for (int i = 0; i < _audioClipNames.Count; i++)
            {
                if (_audioClipNames[i] != audioName) 
                    continue;
                
                _audioSources[i].Stop();
                _audioClipNames[i] = string.Empty;
            }
        }

        public void StopAllSounds()
        {
            for (int i = 0; i < _audioClipNames.Count; i++)
            {
                _audioSources[i].Stop();
                _audioClipNames[i] = string.Empty;
            }
        }
    }
}