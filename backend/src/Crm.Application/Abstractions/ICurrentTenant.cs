namespace Crm.Application.Abstractions;

public interface ICurrentTenant
{
    Guid TenantId { get; }
    bool HasTenant { get; }
}

