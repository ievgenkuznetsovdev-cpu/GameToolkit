using System.Threading;
using Cysharp.Threading.Tasks;

namespace IKDev.Core.AddressablesService
{
    public sealed class DummyRemoteCatalogResolver : IRemoteCatalogResolver
    {
        public bool IsRemoteInitialized => true;
        
        public UniTask InitializeRemoteCatalog(CancellationToken cancellationToken) => 
            UniTask.CompletedTask;

        public UniTask WaitForRemoteCatalogInitialization() => 
            UniTask.CompletedTask;
    }
}