using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CreateGitLabSelfManagedIntegrationDetail
{
    /// <summary>
    /// The URL of the self-managed GitLab instance.
    /// </summary>
    [JsonPropertyName("instanceUrl")]
    public required string InstanceUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The personal access token used to authenticate with the self-managed GitLab instance.
    /// </summary>
    [JsonPropertyName("accessToken")]
    public required string AccessToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
