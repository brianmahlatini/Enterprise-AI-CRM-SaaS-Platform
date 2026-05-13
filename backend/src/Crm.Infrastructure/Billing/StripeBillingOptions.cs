namespace Crm.Infrastructure.Billing;

public sealed class StripeBillingOptions
{
    public string SecretKey { get; init; } = string.Empty;
    public string WebhookSecret { get; init; } = string.Empty;
    public string MonthlyPriceId { get; init; } = string.Empty;
    public string AnnualPriceId { get; init; } = string.Empty;
}

