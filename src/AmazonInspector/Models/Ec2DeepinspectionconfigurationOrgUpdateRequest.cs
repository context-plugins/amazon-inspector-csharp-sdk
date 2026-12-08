using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Ec2DeepinspectionconfigurationOrgUpdateRequest
{
    /// <summary>
    /// The Amazon Inspector deep inspection custom paths you are adding for your organization.
    /// </summary>
    [JsonPropertyName("orgPackagePaths")]
    public required IReadOnlyList<string> OrgPackagePaths
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Ec2DeepinspectionconfigurationOrgUpdateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrgPackagePaths.ValueEquals(other.OrgPackagePaths)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrgPackagePaths);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
