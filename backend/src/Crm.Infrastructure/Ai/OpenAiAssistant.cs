using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Crm.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace Crm.Infrastructure.Ai;

public sealed class OpenAiAssistant(HttpClient httpClient, IOptions<OpenAiOptions> options) : IAiAssistant
{
    public async Task<LeadScoreResult> ScoreLeadAsync(LeadScoreRequest request, CancellationToken cancellationToken)
    {
        var prompt = $$"""
        Score this B2B CRM lead from 0 to 100 and respond only as JSON with score, rationale, recommendedNextStep.
        Company: {{request.CompanyName}}
        Contact: {{request.ContactName}}
        Email: {{request.Email}}
        Estimated value: {{request.EstimatedValue}}
        Notes: {{request.Notes}}
        """;

        var json = await CreateTextResponseAsync(prompt, cancellationToken);

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            return new LeadScoreResult(
                root.GetProperty("score").GetInt32(),
                root.GetProperty("rationale").GetString() ?? string.Empty,
                root.GetProperty("recommendedNextStep").GetString() ?? string.Empty);
        }
        catch (JsonException)
        {
            return new LeadScoreResult(50, json, "Review the account manually.");
        }
    }

    public Task<string> DraftSalesEmailAsync(string customerContext, string objective, CancellationToken cancellationToken)
    {
        return CreateTextResponseAsync($"Draft a concise enterprise sales email. Context: {customerContext}. Objective: {objective}", cancellationToken);
    }

    public Task<string> SummarizeMeetingAsync(string transcript, CancellationToken cancellationToken)
    {
        return CreateTextResponseAsync($"Summarize this sales meeting with decisions, risks, and next actions:\n{transcript}", cancellationToken);
    }

    private async Task<string> CreateTextResponseAsync(string input, CancellationToken cancellationToken)
    {
        var openAi = options.Value;
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", openAi.ApiKey);
        request.Content = JsonContent.Create(new
        {
            model = openAi.Model,
            input,
            store = false
        });

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        return document.RootElement.TryGetProperty("output_text", out var outputText)
            ? outputText.GetString() ?? string.Empty
            : document.RootElement.ToString();
    }
}

