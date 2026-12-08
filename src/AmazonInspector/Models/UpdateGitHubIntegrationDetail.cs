using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record UpdateGitHubIntegrationDetail
{
    /// <summary>
    /// The authorization code received from GitHub to update the integration.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The installation ID of the GitHub App associated with the integration.
    /// </summary>
    [JsonPropertyName("installationId")]
    public required string InstallationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
