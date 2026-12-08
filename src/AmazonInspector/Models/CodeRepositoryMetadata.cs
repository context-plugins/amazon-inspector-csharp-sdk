using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodeRepositoryMetadata
{
    /// <summary>
    /// The name of the project in the code repository.
    /// </summary>
    [JsonPropertyName("projectName")]
    public required string ProjectName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the code security integration associated with the repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrationArn")]
    public string? IntegrationArn { get; init; }

    /// <summary>
    /// The type of repository provider (such as GitHub, GitLab, etc.).
    /// </summary>
    [JsonPropertyName("providerType")]
    public required string ProviderType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The visibility setting of the repository (public or private).
    /// </summary>
    [JsonPropertyName("providerTypeVisibility")]
    public required string ProviderTypeVisibility
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the last commit that was scanned in the repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastScannedCommitId")]
    public string? LastScannedCommitId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanConfiguration")]
    public ProjectCodeSecurityScanConfiguration? ScanConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onDemandScan")]
    public CodeRepositoryOnDemandScan? OnDemandScan { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
