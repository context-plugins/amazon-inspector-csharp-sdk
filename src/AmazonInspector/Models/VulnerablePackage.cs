using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record VulnerablePackage
{
    /// <summary>
    /// The name of the vulnerable package.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the vulnerable package.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source layer hash of the vulnerable package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceLayerHash")]
    public string? SourceLayerHash { get; init; }

    /// <summary>
    /// The epoch of the vulnerable package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("epoch")]
    public int? Epoch { get; init; }

    /// <summary>
    /// The release of the vulnerable package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("release")]
    public string? Release { get; init; }

    /// <summary>
    /// The architecture of the vulnerable package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arch")]
    public string? Arch { get; init; }

    /// <summary>
    /// The package manager of the vulnerable package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageManager")]
    public string? PackageManager { get; init; }

    /// <summary>
    /// The file path of the vulnerable package.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filePath")]
    public string? FilePath { get; init; }

    /// <summary>
    /// The version of the package that contains the vulnerability fix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fixedInVersion")]
    public string? FixedInVersion { get; init; }

    /// <summary>
    /// The code to run in your environment to update packages with a fix available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remediation")]
    public string? Remediation { get; init; }

    /// <summary>
    /// The Amazon Resource Number (ARN) of the Amazon Web Services Lambda function affected by a finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceLambdaLayerArn")]
    public string? SourceLambdaLayerArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
