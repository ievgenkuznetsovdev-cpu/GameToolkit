
using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace IKDev.Core.AddressablesService
{
    public interface IAddressableService
    {
        UniTask InitializeAsync(IProgress<float> progress, CancellationToken cancellationToken);

        UniTask<bool> IsAssetCached(string assetId);
        UniTask<bool> IsAssetExist(string assetId);
        
        UniTask<Disposable<T>> LoadAsset<T>(string assetId);
        UniTask<Disposable<T>> LoadAsset<T>(AssetReference assetReference);
        UniTask<Disposable<SceneInstance>> LoadSceneAdditive(string assetId);
        UniTask<Disposable<GameObject>> CreateObject(string assetId, Transform parent = null);
        UniTask<Disposable<GameObject>> CreateObject(AssetReference assetReference, Transform parent = null);
        UniTask<Disposable<T>> CreateComponent<T>(string assetId, Transform parent = null, bool inject = false) where T: MonoBehaviour;
        UniTask<Disposable<T>> CreateComponent<T>(AssetReference assetReference, Transform parent = null, bool inject = false) where T: MonoBehaviour;

        
    }
}
