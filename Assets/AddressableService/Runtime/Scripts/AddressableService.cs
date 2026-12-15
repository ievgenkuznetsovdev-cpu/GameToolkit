using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace IKDev.Core.AddressablesService
{
    public sealed class AddressableService : IAddressableService, IInitializable
    {
        private readonly IObjectResolver _objectResolver;
        private readonly IRemoteCatalogResolver _remoteCatalogResolver;
        private readonly AddressableTaskLocker _locker;
        private readonly AddressableCache _cache;
        
        [Inject]
        public AddressableService(IObjectResolver resolver, IRemoteCatalogResolver remoteCatalogResolver)
        {
            _objectResolver = resolver;
            _remoteCatalogResolver = remoteCatalogResolver;
            _locker = new AddressableTaskLocker();
            _cache = new AddressableCache();
        }
        void IInitializable.Initialize()
        {
            InitializeAsync(ProgressReadonly<float>.Create(null), CancellationToken.None).Forget();
        }
        
        public async UniTask InitializeAsync(IProgress<float> progress, CancellationToken cancellationToken)
        {
            await Addressables.InitializeAsync();
            progress.Report(0.4f);
            await _remoteCatalogResolver.InitializeRemoteCatalog(cancellationToken);
            progress.Report(0.8f);
            // do Preload here
        }

        public async UniTask<bool> IsAssetCached(string assetId) =>
            await _cache.CheckAssetToDownload(assetId);

        public async UniTask<bool> IsAssetExist(string assetId)
        {
            await _remoteCatalogResolver.WaitForRemoteCatalogInitialization();
            return Addressables.ResourceLocators.Any(res => res.Keys.Contains(assetId));
        }

        public async UniTask<Disposable<T>> LoadAsset<T>(string assetId)
        {
            var loadTask = new LoadAssetTask<T>(assetId, null, AssetLoadPriority.Immediate);
            await LoadInternal(assetId, loadTask);
            var asset = loadTask.Result;
            return new Disposable<T>(
                asset, 
                Addressables.Release);
        }

        public async UniTask<Disposable<T>> LoadAsset<T>(AssetReference assetReference)
        {
            var assetId = assetReference.AssetGUID;
            var loadTask = new LoadAssetTask<T>(assetReference.SubObjectName, assetReference, AssetLoadPriority.Immediate);
            await LoadInternal(assetId, loadTask);
            var asset = loadTask.Result;
            return new Disposable<T>(
                asset, 
                Addressables.Release);
        }

        public async UniTask<Disposable<GameObject>> CreateObject(string assetId, Transform parent = null)
        {
            var task = new LoadAssetTask<GameObject>(assetId, null, AssetLoadPriority.Immediate);
            await LoadInternal(assetId, task);
            var loadedAsset = task.Result;

            var instance = Object.Instantiate(loadedAsset, parent);
            return new Disposable<GameObject>(
                instance, 
                (obj) =>
                {
                    Object.Destroy(obj);
                    Addressables.Release(loadedAsset);
                });
        }

        public async UniTask<Disposable<GameObject>> CreateObject(AssetReference assetReference, Transform parent = null)
        {
            var assetId = assetReference.AssetGUID;
            var task = new LoadAssetTask<GameObject>(assetReference.SubObjectName, assetReference, AssetLoadPriority.Immediate);
            await LoadInternal(assetId, task);
            var loadedAsset = task.Result;

            var instance = Object.Instantiate(loadedAsset, parent);
            return new Disposable<GameObject>(
                instance, 
                (obj) =>
                {
                    Object.Destroy(obj);
                    Addressables.Release(loadedAsset);
                });
        }

        public async UniTask<Disposable<T>> CreateComponent<T>(string assetId, Transform parent = null, bool inject = false) where T : MonoBehaviour
        {
            var gameObject = await CreateObject(assetId, parent);
            var result = gameObject.Value.GetComponent<T>();
            
            if (inject)
                _objectResolver.InjectGameObject(gameObject.Value);

            return new Disposable<T>(
                result, 
                _ => { gameObject.Dispose(); });
        }

        public async UniTask<Disposable<T>> CreateComponent<T>(AssetReference assetReference, Transform parent = null, bool inject = false) where T : MonoBehaviour
        {
            var gameObject = await CreateObject(assetReference, parent);
            var result = gameObject.Value.GetComponent<T>();
            
            if (inject)
                _objectResolver.InjectGameObject(gameObject.Value);

            return new Disposable<T>(
                result, 
                _ => { gameObject.Dispose(); });
        }
        
        public async UniTask<Disposable<SceneInstance>> LoadSceneAdditive(string assetId)
        {
            var task = new LoadSceneTask(assetId, AssetLoadPriority.Immediate);
            await LoadInternal(assetId, task);
            var loadedScene = task.Result;

            return new Disposable<SceneInstance>(
                loadedScene, 
                _ => { Addressables.UnloadSceneAsync(loadedScene); });
        }


        private async UniTask LoadInternal(string assetId, AssetTaskBase taskBase)
        {
            try
            {
                if (_locker.TryGetValue(assetId, out var loadingTask))
                    await loadingTask;

                _locker.TryAdd(assetId, taskBase);

                await taskBase.Run();
            }
            finally
            {
                _locker.TryRemove(assetId, out _);
            }
        }
        
        private sealed class AddressableTaskLocker : ConcurrentDictionary<string, AssetTaskBase>
        {
        
        }
        
        private sealed class AddressableCache
        {
            private readonly HashSet<string> _cachedObjects = new();
        
            public async UniTask<bool> CheckAssetToDownload(string assetId)
            {
                // If asset is already in memory, it must've been cached
                if (_cachedObjects.Contains(assetId))
                    return true;

                try
                {
                    var handle = Addressables.GetDownloadSizeAsync(assetId);
                    var bytesToDownload = await handle;
                    Addressables.Release(handle);

                    if (bytesToDownload == 0)
                        _cachedObjects.Add(assetId);

                    return bytesToDownload <= 0;
                }
                catch (Exception e)
                {
                    Debug.unityLogger.LogError(nameof(AddressableCache), $"Exception: {e.Message}");
                    return false;
                }
            }
        }
    }
}
