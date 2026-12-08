using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record RemoveAttributesFromFindingsRequest
{
    /// <summary>
    /// The ARNs that specify the findings that you want to remove attributes from.
    /// </summary>
    [JsonPropertyName("findingArns")]
    public required IReadOnlyList<string> FindingArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The array of attribute keys that you want to remove from specified findings.
    /// </summary>
    [JsonPropertyName("attributeKeys")]
    public required IReadOnlyList<string> AttributeKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RemoveAttributesFromFindingsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingArns.ValueEquals(other.FindingArns)
            && AttributeKeys.ValueEquals(other.AttributeKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingArns);
        hash.AddValue(AttributeKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
