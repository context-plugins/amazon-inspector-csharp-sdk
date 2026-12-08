using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record UpdateGitLabSelfManagedIntegrationDetail
{
    /// <summary>
    /// The authorization code received from the self-managed GitLab instance to update the integration.
    /// </summary>
    [JsonPropertyName("authCode")]
    public required string AuthCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
