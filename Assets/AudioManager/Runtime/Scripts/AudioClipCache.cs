using System;
using System.Collections.Generic;
using IKDev.Core.AddressablesService;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace IKDev.Core.AudioManager
{
    public class AudioClipCache : IDisposable
    {
        private readonly IAddressableService _addressableService;
        private readonly Dictionary<string, AudioClipSettings> _clipSettings = new Dictionary<string, AudioClipSettings>();
        private readonly Dictionary<string, AudioClip> _audioClips = new Dictionary<string, AudioClip>();
        private readonly Dictionary<string, AudioType> _audioTypes = new Dictionary<string, AudioType>();
        private readonly Dictionary<string, IDisposable> _disposables = new Dictionary<string, IDisposable>();

        public AudioClipCache(IAddressableService addressableService)
        {
            _addressableService = addressableService;
        }

        public async UniTask LoadAudioGroup(AudioGroupHolder audioGroup)
        {
            foreach (var clipData in audioGroup.AudioClips)
            {
                if (_audioClips.ContainsKey(clipData.AudioClipName))
                    continue;

                AudioClip clip;
                if (clipData.AudioClip != null)
                {
                    clip = clipData.AudioClip;
                }
                else
                {
                    var disposable = await _addressableService.LoadAsset<AudioClip>(clipData.AudioClipReference);
                    _disposables.Add(clipData.AudioClipName, disposable);
                    clip = disposable.Value;
                }

                _clipSettings[clipData.AudioClipName] = clipData.Settings;
                _audioClips[clipData.AudioClipName] = clip;
                _audioTypes[clipData.AudioClipName] = clipData.AudioType;
            }
        }
        
        public void UnloadAudioGroup(AudioGroupHolder audioGroup)
        {
            foreach (var clipData in audioGroup.AudioClips)
            {
                if (!_audioClips.ContainsKey(clipData.AudioClipName)) 
                    continue;
                
                _audioClips.Remove(clipData.AudioClipName);
                _audioTypes.Remove(clipData.AudioClipName);
                _clipSettings.Remove(clipData.AudioClipName);
                _disposables[clipData.AudioClipName].Dispose();
                _disposables.Remove(clipData.AudioClipName);
            }
        }

        public bool TryGetClip(string clipName, out AudioClip clip, out AudioClipSettings settings)
        {
            clip = null;
            settings = null;

            if (!_audioClips.TryGetValue(clipName, out clip))
                return false;

            _clipSettings.TryGetValue(clipName, out settings);
            return true;
        }

        public AudioType GetAudioType(string clipName) =>
            _audioTypes.GetValueOrDefault(clipName, AudioType.Master);

        public void Dispose()
        {
            foreach (var disposable in _disposables)
            {
                disposable.Value.Dispose();
                _disposables.Remove(disposable.Key);
            }

            _disposables.Clear();
            _clipSettings.Clear();
            _audioClips.Clear();
            _audioTypes.Clear();
        }
        
    }
}