using Crm.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Crm.Infrastructure.Persistence.Configurations;

public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Slug).HasMaxLength(80).IsRequired();
        builder.Property(x => x.OwnerEmail).HasMaxLength(254).IsRequired();
        builder.Property(x => x.PlanCode).HasMaxLength(40).IsRequired();
        builder.Property(x => x.StripeCustomerId).HasMaxLength(120);
        builder.Property(x => x.StripeSubscriptionId).HasMaxLength(120);
        builder.HasIndex(x => x.Slug).IsUnique();
    }
}

