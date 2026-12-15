# Changelog

## [0.1.0] - 2026-12-15
### Added
- `AudioManager` MonoBehaviour with VContainer injection, audio group loading/unloading, and play/stop API
- `AudioPlayer` per-type player with pooled AudioSources and AudioMixerGroup routing
- `AudioClipCache` for Addressables-based clip loading with automatic disposal
- `AudioGroupHolder` ScriptableObject for grouping audio clip definitions
- `AudioClipData` serializable class with direct clip and Addressable AssetReference support
- `AudioClipSettings` with loop and random pitch variance options
- `AudioManagerSettings` ScriptableObject for configuring audio player pools per AudioType
- `AudioType` enum: `Master`, `Sfx`, `Voice`, `Music`
- `AudioClipPlayerBase`, `AudioClipPlayer`, `RandomAudioClipPlayer` MonoBehaviour components for designer-driven playback
