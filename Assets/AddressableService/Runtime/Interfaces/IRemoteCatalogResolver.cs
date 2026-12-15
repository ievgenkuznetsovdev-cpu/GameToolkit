using System.Threading;
using Cysharp.Threading.Tasks;

namespace IKDev.Core.AddressablesService
{
    public interface IRemoteCatalogResolver
    {
        bool IsRemoteInitialized { get; }
        UniTask InitializeRemoteCatalog(CancellationToken cancellationToken);
        UniTask WaitForRemoteCatalogInitialization();
    }
}