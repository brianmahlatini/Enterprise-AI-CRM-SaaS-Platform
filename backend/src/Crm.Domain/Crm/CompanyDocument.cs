using Crm.Domain.Common;

namespace Crm.Domain.Crm;

public sealed class CompanyDocument : TenantEntity
{
    private CompanyDocument()
    {
    }

    public CompanyDocument(Guid tenantId, Guid uploadedByUserId, string fileName, string contentType, string storageKey)
        : base(tenantId)
    {
        UploadedByUserId = uploadedByUserId;
        FileName = fileName.Trim();
        ContentType = contentType.Trim();
        StorageKey = storageKey.Trim();
    }

    public Guid UploadedByUserId { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public string StorageKey { get; private set; } = string.Empty;
}

