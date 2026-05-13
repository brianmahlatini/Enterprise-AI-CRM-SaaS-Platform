namespace Crm.Infrastructure.Ai;

public sealed class OpenAiOptions
{
    public string ApiKey { get; init; } = string.Empty;
    public string Model { get; init; } = "gpt-5.4";
}

