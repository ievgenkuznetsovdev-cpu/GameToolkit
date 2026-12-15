using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace IKDev.Core.AddressablesService
{
    public abstract class AssetTaskBase
    {
        protected float PercentCompleted;
        
        private AssetTaskAwaiter _awaiter;
        private bool _isReference;

        public Action OnStart;
        public Action OnComplete;
        
        public string AssetId { get; private set; }
        public AssetReference Reference { get; private set; }
        public AssetLoadPriority Priority { get; set; }
        public long FileSize { get; private set; }
        public bool IsCompleted { get; protected set; }
        public ProgressReadonly<float> Progress { get; }
        
        public Exception Exception { get; private set; }
        public bool IsError => Exception != null;

        protected AssetTaskBase(string assetId, AssetReference reference, AssetLoadPriority priority)
        {
            AssetId = assetId;
            Reference = reference;
            _isReference = reference != null;
            
            Priority = priority;

            IsCompleted = false;
            Progress = ProgressReadonly<float>.Create(null);
        }

        public async UniTask Run()
        {
            AsyncOperationHandle? handleToRelease = null;

            try
            {
                await SetFileSize();
                
                OnStart?.Invoke();

                if (_isReference)
                    handleToRelease = await LoadAssetReference();
                else
                    handleToRelease = await LoadAsset();
            }
            catch (Exception ex)
            {
                ReleaseHandle(handleToRelease);
                SetError(ex);
            }
            finally
            {
                IsCompleted = true;
                OnComplete?.Invoke();
            }
        }

        protected abstract UniTask<AsyncOperationHandle?> LoadAsset();
        protected abstract UniTask<AsyncOperationHandle?> LoadAssetReference();
        
        public AssetTaskAwaiter GetAwaiter()
        {
            _awaiter = new AssetTaskAwaiter(this);
            return _awaiter;
        }

        protected async UniTask SetFileSize()
        {
            var fileSizeHandle = Addressables.GetDownloadSizeAsync(AssetId);
            await fileSizeHandle;
            if (fileSizeHandle.Status == AsyncOperationStatus.Failed)
                throw fileSizeHandle.OperationException;
            
            FileSize = fileSizeHandle.Result;
            Addressables.Release(fileSizeHandle);
        }
        
        protected void SetError(Exception ex)
        {
            Exception = ex;
            Debug.LogError($"[{nameof(AssetTaskBase)}] Download error [{AssetId}]:{ex.Message}");
        }
        
        protected void GetNestedExceptionsFormatted(StringBuilder sb, AsyncOperationHandle handle, int depth = 0)
        {
            for (var i = 0; i < depth; i++)
                sb.Append("\t");
            sb.AppendLine(handle.OperationException?.Message);

            var dependencies = new List<AsyncOperationHandle>();
            handle.GetDependencies(dependencies);

            foreach (var dependency in dependencies)
                GetNestedExceptionsFormatted(sb, dependency, depth + 1);
        }
        
        protected bool ValidateHandle(AsyncOperationHandle? value)
        {
            if (!value.HasValue)
            {
                SetError(new Exception($"{nameof(AssetTaskBase)} Can't get value for asset id {AssetId}"));
                return false;
            }
                
            if (value.Value.Status == AsyncOperationStatus.Failed)
            {                
                SetError(value.Value.OperationException);
                return false;
            }

            return true;
        }
        
        protected void ReleaseHandle(AsyncOperationHandle? handle)
        {
            if (handle.HasValue)
                Addressables.Release(handle.Value);
        }
    }
}