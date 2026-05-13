using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Crm.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace Crm.Infrastructure.Files;

public sealed class S3FileStorage(IOptions<S3StorageOptions> options) : IFileStorage
{
    public string BuildTenantStorageKey(Guid tenantId, string fileName)
    {
        var safeName = string.Join("-", fileName.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
        return $"tenants/{tenantId}/documents/{Guid.NewGuid():N}-{safeName}";
    }

    public Task<FileUploadTicket> CreateUploadTicketAsync(string storageKey, string contentType, CancellationToken cancellationToken)
    {
        var s3 = options.Value;
        using var client = new AmazonS3Client(RegionEndpoint.GetBySystemName(s3.Region));
        var request = new GetPreSignedUrlRequest
        {
            BucketName = s3.Bucket,
            Key = storageKey,
            Verb = HttpVerb.PUT,
            ContentType = contentType,
            Expires = DateTime.UtcNow.AddMinutes(15)
        };

        return Task.FromResult(new FileUploadTicket(storageKey, client.GetPreSignedURL(request)));
    }
}

