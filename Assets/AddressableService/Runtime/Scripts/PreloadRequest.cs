namespace IKDev.Core.AddressablesService
{
    public struct PreloadRequest
    {
        public string AssetId { get; set; }
        public AssetLoadPriority Priority { get; set; }
    }
}