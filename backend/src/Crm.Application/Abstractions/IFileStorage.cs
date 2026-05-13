namespace Crm.Application.Abstractions;

public interface IFileStorage
{
    string BuildTenantStorageKey(Guid tenantId, string fileName);
    Task<FileUploadTicket> CreateUploadTicketAsync(string storageKey, string contentType, CancellationToken cancellationToken);
}

public sealed record FileUploadTicket(string StorageKey, string UploadUrl);

