# Changelog

## [0.1.0] - 2026-12-15
### Added
- `IAddressableService` interface with async asset loading, instantiation, and scene loading
- `IRemoteCatalogResolver` interface for pluggable remote catalog initialization
- `AddressableService` implementation with VContainer DI, concurrent load deduplication, and built-in cache checking
- `DummyRemoteCatalogResolver` no-op implementation for local-only projects
- `Disposable<T>` RAII wrapper for automatic Addressable handle release
- `AssetTaskBase`, `LoadAssetTask<T>`, `LoadSceneTask` — priority-based async load operations
- `AssetLoadPriority` enum (`Low`, `Normal`, `High`, `Immediate`)
- `PreloadRequest` struct for batching preload operations
- `ProgressReadonly<T>` progress reporter with change-only filtering
- `AssetTaskAwaiter` custom awaiter for `AssetTaskBase`
