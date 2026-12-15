# Addressable Service

Async Addressables wrapper with caching, priority-based loading, and automatic resource disposal, built on [UniTask](https://github.com/Cysharp/UniTask) and [VContainer](https://github.com/hadashiA/VContainer).

## Features

- Async asset loading and instantiation via UniTask
- Automatic resource disposal with `Disposable<T>` wrapper
- Priority-based loading (`Low`, `Normal`, `High`, `Immediate`)
- Built-in download cache checking
- Additive scene loading support
- VContainer dependency injection for instantiated objects
- Remote catalog resolution with pluggable `IRemoteCatalogResolver`
- Concurrent load deduplication — parallel requests for the same asset share one load operation
- Progress reporting via `ProgressReadonly<T>`

## Requirements

- Unity 6000.0+
- [UniTask](https://github.com/Cysharp/UniTask)
- [VContainer](https://github.com/hadashiA/VContainer) 1.19.0+
- [Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@1.21/manual/index.html) 1.21.21+

## Installation

### Via Unity Package Manager (Git URL)

Add the following to your project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.ievgen_kuznetsov_dev.addressableservice": "https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/AddressableService#addressable-service/v0.1.0",
    "com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask",
    "jp.hadashikick.vcontainer": "https://github.com/hadashiA/VContainer.git?path=VContainer/Assets/VContainer#1.19.0",
    "com.unity.addressables": "1.21.21"
  }
}
```

Or in Unity: **Window > Package Manager > + > Add package from git URL** and enter:

```
https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/AddressableService#addressable-service/v0.1.0
```

### Via local path (for development)

```json
{
  "dependencies": {
    "com.ievgen_kuznetsov_dev.addressableservice": "file:../GameToolkit/Assets/AddressableService"
  }
}
```

## Usage

### 1. Register with VContainer

```csharp
using VContainer;
using VContainer.Unity;
using IKDev.Core.AddressablesService;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<IRemoteCatalogResolver, DummyRemoteCatalogResolver>(Lifetime.Singleton);
        builder.Register<IAddressableService, AddressableService>(Lifetime.Singleton)
            .As<IInitializable>();
    }
}
```

### 2. Load and use assets

```csharp
using IKDev.Core.AddressablesService;
using Cysharp.Threading.Tasks;
using VContainer;

public class AssetConsumer
{
    private readonly IAddressableService _addressableService;

    [Inject]
    public AssetConsumer(IAddressableService addressableService)
    {
        _addressableService = addressableService;
    }

    public async UniTaskVoid LoadSprite()
    {
        // Load an asset — disposed automatically when you call Dispose()
        using var sprite = await _addressableService.LoadAsset<Sprite>("my-sprite-key");
        // Use sprite.Value ...
    }

    public async UniTaskVoid SpawnPrefab()
    {
        // Instantiate a prefab with automatic cleanup
        var obj = await _addressableService.CreateObject("my-prefab-key");
        // obj.Value is the instantiated GameObject
        // Call obj.Dispose() to destroy the instance and release the asset
    }

    public async UniTaskVoid SpawnWithInjection()
    {
        // Instantiate and inject dependencies via VContainer
        var enemy = await _addressableService.CreateComponent<EnemyController>(
            "enemy-prefab", parent: null, inject: true);
    }
}
```

### 3. Load scenes additively

```csharp
var scene = await _addressableService.LoadSceneAdditive("my-scene-key");
// scene.Dispose() unloads the scene
```

## API Reference

| Type | Description |
|------|-------------|
| `IAddressableService` | Main interface — initialize, load assets, instantiate objects, load scenes |
| `IRemoteCatalogResolver` | Interface for remote catalog initialization (implement for CCD/custom CDN) |
| `AddressableService` | Concrete implementation with VContainer DI and load deduplication |
| `DummyRemoteCatalogResolver` | No-op resolver for projects without remote catalogs |
| `Disposable<T>` | RAII wrapper that releases the Addressable handle on `Dispose()` |
| `AssetTaskBase` | Base class for async load operations with progress and error handling |
| `LoadAssetTask<T>` | Loads a single asset by key or `AssetReference` |
| `LoadSceneTask` | Loads a scene additively by key |
| `AssetLoadPriority` | Enum: `Low`, `Normal`, `High`, `Immediate` |
| `PreloadRequest` | Struct pairing an asset ID with a load priority |
| `ProgressReadonly<T>` | `IProgress<T>` implementation with change-only reporting |
| `AssetTaskAwaiter` | Custom awaiter enabling `await` on `AssetTaskBase` |

## License

See [LICENSE](LICENSE) for details.
