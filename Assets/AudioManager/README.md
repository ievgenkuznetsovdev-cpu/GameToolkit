# Audio Manager

Audio management system with Addressables-based clip loading, audio groups, and mixer routing, built on [UniTask](https://github.com/Cysharp/UniTask) and [VContainer](https://github.com/hadashiA/VContainer).

## Features

- Addressables-based audio clip loading with automatic resource disposal
- Audio group system — load/unload sets of clips via `AudioGroupHolder` ScriptableObjects
- Per-clip settings: looping, random pitch variance
- Audio type routing (`Master`, `Sfx`, `Voice`, `Music`) with AudioMixer group support
- Configurable audio player pools per audio type
- MonoBehaviour components for designer-friendly playback (`AudioClipPlayer`, `RandomAudioClipPlayer`)
- Round-robin or random clip selection for variation
- Direct and Addressable clip references supported side-by-side
- VContainer dependency injection integration

## Requirements

- Unity 6000.0+
- [UniTask](https://github.com/Cysharp/UniTask)
- [VContainer](https://github.com/hadashiA/VContainer) 1.19.0+
- [Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@1.21/manual/index.html) 1.21.21+
- [Addressable Service](https://github.com/ievgenkuznetsovdev-cpu/GameToolkit/tree/develop/Assets/AddressableService) 0.1.0+

## Installation

### Via Unity Package Manager (Git URL)

Add the following to your project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.ievgen_kuznetsov_dev.audiomanager": "https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/AudioManager#audio-manager/v0.1.0",
    "com.ievgen_kuznetsov_dev.addressableservice": "https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/AddressableService#addressable-service/v0.1.0",
    "com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask",
    "jp.hadashikick.vcontainer": "https://github.com/hadashiA/VContainer.git?path=VContainer/Assets/VContainer#1.19.0",
    "com.unity.addressables": "1.21.21"
  }
}
```

Or in Unity: **Window > Package Manager > + > Add package from git URL** and enter:

```
https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/AudioManager#audio-manager/v0.1.0
```

### Via local path (for development)

```json
{
  "dependencies": {
    "com.ievgen_kuznetsov_dev.audiomanager": "file:../GameToolkit/Assets/AudioManager"
  }
}
```

## Usage

### 1. Create AudioManagerSettings

Right-click in the Project window: **Create > IKDev > AudioManagerSettings**

Configure audio player pools for each audio type (Sfx, Music, Voice, etc.), setting the number of default AudioSources and the AudioMixerGroup for each.

### 2. Create AudioGroupHolder assets

Right-click in the Project window: **Create > IKDev > AudioGroup**

Add audio clips to the group — each entry defines:
- A clip name (used as the playback key)
- A direct `AudioClip` reference or an Addressable `AssetReference`
- The `AudioType` (Master, Sfx, Voice, Music)
- `AudioClipSettings` (loop, random pitch, pitch variance)

### 3. Set up the AudioManager MonoBehaviour

Add `AudioManager` to a GameObject in your scene. Assign the `AudioManagerSettings` and `AudioMixer` references. VContainer will inject the `IAddressableService` dependency automatically.

### 4. Load audio groups and play sounds

```csharp
using IKDev.Core.AudioManager;
using Cysharp.Threading.Tasks;

public class GameAudio
{
    public async UniTask Setup(AudioGroupHolder uiSounds)
    {
        // Load a group of audio clips into the cache
        await AudioManager.Instance.LoadAudioGroup(uiSounds);
    }

    public void PlayButtonClick()
    {
        // Play a sound by name
        AudioManager.Instance.PlaySound("ui_button_click");
    }

    public void PlayBackgroundMusic()
    {
        // Play music (always routes through the Music audio player)
        AudioManager.Instance.PlayMusic("main_theme");
    }

    public void Cleanup(AudioGroupHolder uiSounds)
    {
        // Unload when no longer needed — releases Addressable handles
        AudioManager.Instance.UnloadAudioGroup(uiSounds);
    }
}
```

### 5. Use component-based playback

Attach `AudioClipPlayer` or `RandomAudioClipPlayer` to GameObjects for designer-driven audio:

- **AudioClipPlayer** — plays a single named clip; call `Play()` / `Stop()` from UnityEvents or code
- **RandomAudioClipPlayer** — plays from a list of clip names, either randomly or round-robin

## API Reference

| Type | Description |
|------|-------------|
| `AudioManager` | Main MonoBehaviour — loads audio groups, plays/stops sounds and music |
| `AudioPlayer` | Per-audio-type player with pooled AudioSources and mixer group routing |
| `AudioClipCache` | Internal cache mapping clip names to loaded AudioClips with Addressable disposal |
| `AudioGroupHolder` | ScriptableObject holding a list of `AudioClipData` entries |
| `AudioClipData` | Serializable data class — clip name, reference, audio type, and settings |
| `AudioClipSettings` | Serializable settings — loop, random pitch, pitch variance |
| `AudioManagerSettings` | ScriptableObject configuring audio player pools per `AudioType` |
| `AudioType` | Enum: `Master`, `Sfx`, `Voice`, `Music` |
| `AudioClipPlayerBase` | Abstract MonoBehaviour base for component-based playback |
| `AudioClipPlayer` | Component that plays a single named audio clip |
| `RandomAudioClipPlayer` | Component that plays a random or round-robin clip from a list |

## License

See [LICENSE](LICENSE) for details.
