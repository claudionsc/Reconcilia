namespace Core.Infra.Storage;

internal sealed class StoredReconciliationFiles
{
    public Guid ReconciliationId { get; set; }
    public string InternalFileName { get; set; } = string.Empty;
    public byte[] InternalContent { get; set; } = [];
    public string ExternalFileName { get; set; } = string.Empty;
    public byte[] ExternalContent { get; set; } = [];
}
