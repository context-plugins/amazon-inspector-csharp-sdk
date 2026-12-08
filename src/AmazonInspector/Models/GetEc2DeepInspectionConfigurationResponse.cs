using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record GetEc2DeepInspectionConfigurationResponse
{
    /// <summary>
    /// The Amazon Inspector deep inspection custom paths for your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packagePaths")]
    public IReadOnlyList<string>? PackagePaths { get; init; }

    /// <summary>
    /// The Amazon Inspector deep inspection custom paths for your organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orgPackagePaths")]
    public IReadOnlyList<string>? OrgPackagePaths { get; init; }

    /// <summary>
    /// The activation status of Amazon Inspector deep inspection in your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// An error message explaining why Amazon Inspector deep inspection configurations could not be retrieved for your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEc2DeepInspectionConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PackagePaths.ValueEquals(other.PackagePaths)
            && OrgPackagePaths.ValueEquals(other.OrgPackagePaths)
            && Status.ValueEquals(other.Status)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PackagePaths);
        hash.AddValue(OrgPackagePaths);
        hash.AddValue(Status);
        hash.AddValue(ErrorMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
