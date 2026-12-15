using System;
using System.Collections.Generic;
using IKDev.Core.AddressablesService;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using VContainer;

namespace IKDev.Core.AudioManager
{
    public class AudioManager : MonoBehaviour,IDisposable
    {
        public static AudioManager Instance;
        
        [SerializeField] private AudioManagerSettings _settings;
        [SerializeField] private AudioMixer _audioMixer;

        private AudioClipCache _clipCache;
        private Dictionary<AudioType, AudioPlayer> _audioPlayers = new Dictionary<AudioType, AudioPlayer>();
        
        public bool IsInitialized { get; private set; }

        [Inject]
        public void Construct(IAddressableService addressableService)
        {
            _clipCache = new AudioClipCache(addressableService);
            InitializeAsync().Forget();
        }

        private async UniTask InitializeAsync()
        {
            IsInitialized = false;

            await CreateAudioPlayers();

            IsInitialized = true;
        }
        
        private void Awake()
        {
            DontDestroyOnLoad(this);
            Instance = this;
        }

        public async UniTask LoadAudioGroup(AudioGroupHolder audioGroup) =>
            await _clipCache.LoadAudioGroup(audioGroup);

        public void UnloadAudioGroup(AudioGroupHolder audioGroup) =>
            _clipCache.UnloadAudioGroup(audioGroup);

        public void PlaySound(string audioName, AudioSource audioSource = null, AudioClipSettings audioSettings = null)
        {
            if (!_clipCache.TryGetClip(audioName, out var clip, out var settings))
            {
                Debug.LogWarning($"Audio clip '{audioName}' not found in cache.");
                return;
            }

            var audioType = _clipCache.GetAudioType(audioName);
            if (_audioPlayers.TryGetValue(audioType, out var player))
                player.PlaySound(
                    audioName, 
                    clip, 
                    audioSettings ?? settings, 
                    audioSource);
        }

        public void PlayMusic(string audioName)
        {
            if (!_clipCache.TryGetClip(audioName, out var clip, out var settings))
            {
                Debug.LogWarning($"Audio clip '{audioName}' not found in cache.");
                return;
            }

            if (_audioPlayers.TryGetValue(AudioType.Music, out var player))
                player.PlaySound(audioName, clip, settings);
        }

        public void StopSound(string audioName)
        {
            foreach (var player in _audioPlayers.Values)
                player.StopSound(audioName);
        }

        public void StopAllSounds()
        {
            foreach (var player in _audioPlayers.Values)
                player.StopAllSounds();
        }

        private async UniTask CreateAudioPlayers()
        {
            _audioPlayers = new Dictionary<AudioType, AudioPlayer>();
            foreach (var playerConfig in _settings.AudioPlayerConfigs)
            {
                var audioPlayerObject = new GameObject($"AudioPlayer_{playerConfig.AudioType.ToString()}");
                DontDestroyOnLoad(audioPlayerObject);
                audioPlayerObject.transform.SetParent(transform);

                var player = audioPlayerObject.AddComponent<AudioPlayer>();
                player.Initialize(playerConfig.DefaultSources, playerConfig.AudioMixerGroup);
                _audioPlayers.Add(playerConfig.AudioType, player);
            }

            await UniTask.Yield();
        }

        public void Dispose()
        {
            _clipCache?.Dispose();
        }
    }
}
