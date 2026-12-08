using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Ec2DeepinspectionconfigurationUpdateRequest
{
    /// <summary>
    /// Specify TRUE to activate Amazon Inspector deep inspection in your account, or FALSE to deactivate. Member accounts in an organization cannot deactivate deep inspection, instead the delegated administrator for the organization can deactivate a member account using BatchUpdateMemberEc2DeepInspectionStatus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activateDeepInspection")]
    public bool? ActivateDeepInspection { get; init; }

    /// <summary>
    /// The Amazon Inspector deep inspection custom paths you are adding for your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packagePaths")]
    public IReadOnlyList<string>? PackagePaths { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ec2DeepinspectionconfigurationUpdateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActivateDeepInspection.ValueEquals(other.ActivateDeepInspection)
            && PackagePaths.ValueEquals(other.PackagePaths)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActivateDeepInspection);
        hash.AddValue(PackagePaths);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
