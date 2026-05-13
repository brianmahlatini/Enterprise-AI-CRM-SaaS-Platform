using Crm.Application.Abstractions;
using Crm.Domain.Crm;
using MediatR;

namespace Crm.Application.Documents;

public sealed record CreateDocumentUploadCommand(string FileName, string ContentType) : IRequest<DocumentUploadDto>;

public sealed record DocumentUploadDto(Guid DocumentId, string StorageKey, string UploadUrl);

public sealed class CreateDocumentUploadCommandHandler(
    IApplicationDbContext dbContext,
    ICurrentTenant currentTenant,
    ICurrentUser currentUser,
    IFileStorage fileStorage)
    : IRequestHandler<CreateDocumentUploadCommand, DocumentUploadDto>
{
    public async Task<DocumentUploadDto> Handle(CreateDocumentUploadCommand request, CancellationToken cancellationToken)
    {
        var storageKey = fileStorage.BuildTenantStorageKey(currentTenant.TenantId, request.FileName);
        var ticket = await fileStorage.CreateUploadTicketAsync(storageKey, request.ContentType, cancellationToken);
        var document = new CompanyDocument(currentTenant.TenantId, currentUser.UserId, request.FileName, request.ContentType, storageKey);

        dbContext.CompanyDocuments.Add(document);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new DocumentUploadDto(document.Id, ticket.StorageKey, ticket.UploadUrl);
    }
}
