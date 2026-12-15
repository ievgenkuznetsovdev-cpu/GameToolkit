using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace IKDev.Core.AddressablesService
{
    public sealed class LoadSceneTask : AssetTaskBase
    {
        public SceneInstance Result { get; private set; }
        
        public LoadSceneTask(string assetId, AssetLoadPriority priority) : base(assetId, null, priority)
        {
            
        }

        protected override async UniTask<AsyncOperationHandle?> LoadAsset()
        {
            AsyncOperationHandle? handleToRelease = null;
            var loadAssetHandle = Addressables.LoadSceneAsync(AssetId, LoadSceneMode.Additive);
            handleToRelease = loadAssetHandle;
            
            if(handleToRelease.HasValue)
                await handleToRelease.Value;
            
            if (ValidateHandle(handleToRelease))
                Result = loadAssetHandle.Result;
            else
                ReleaseHandle(handleToRelease);
            return handleToRelease;
        }

        protected override UniTask<AsyncOperationHandle?> LoadAssetReference() =>
            LoadAsset();
    }
}