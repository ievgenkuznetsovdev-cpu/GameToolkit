using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace IKDev.Core.AddressablesService
{
    public sealed class LoadAssetTask<T> : AssetTaskBase
    {
        public T Result { get; private set; }
        
        public LoadAssetTask(string assetId, AssetReference reference, AssetLoadPriority priority) : base(assetId, reference, priority)
        {
            
        }

        protected override async UniTask<AsyncOperationHandle?> LoadAsset()
        {
            AsyncOperationHandle? handleToRelease = null;
            var loadAssetHandle = Addressables.LoadAssetAsync<T>(AssetId);
            handleToRelease = loadAssetHandle;
            
            await ValidateHandle(handleToRelease, loadAssetHandle);
            
            return handleToRelease;
        }

        protected override async UniTask<AsyncOperationHandle?> LoadAssetReference()
        {
            AsyncOperationHandle? handleToRelease = null;
            var loadAssetHandle = Addressables.LoadAssetAsync<T>(Reference);
            handleToRelease = loadAssetHandle;
            
            await ValidateHandle(handleToRelease, loadAssetHandle);
            
            return handleToRelease;
        }
        
        private async UniTask ValidateHandle(AsyncOperationHandle? handleToRelease, AsyncOperationHandle<T> loadAssetHandle)
        {
            if(handleToRelease.HasValue)
                await handleToRelease.Value;

            if (ValidateHandle(handleToRelease))
                Result = loadAssetHandle.Result;
            else
                ReleaseHandle(handleToRelease);
        }
    }
}