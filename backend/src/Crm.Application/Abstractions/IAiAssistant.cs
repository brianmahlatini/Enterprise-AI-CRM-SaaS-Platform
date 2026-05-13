namespace Crm.Application.Abstractions;

public interface IAiAssistant
{
    Task<LeadScoreResult> ScoreLeadAsync(LeadScoreRequest request, CancellationToken cancellationToken);
    Task<string> DraftSalesEmailAsync(string customerContext, string objective, CancellationToken cancellationToken);
    Task<string> SummarizeMeetingAsync(string transcript, CancellationToken cancellationToken);
}

public sealed record LeadScoreRequest(string CompanyName, string ContactName, string Email, decimal EstimatedValue, string Notes);
public sealed record LeadScoreResult(int Score, string Rationale, string RecommendedNextStep);

