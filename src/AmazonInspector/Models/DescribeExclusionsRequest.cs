using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record DescribeExclusionsRequest
{
    /// <summary>
    /// The list of ARNs that specify the exclusions that you want to describe.
    /// </summary>
    [JsonPropertyName("exclusionArns")]
    public required IReadOnlyList<string> ExclusionArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The locale into which you want to translate the exclusion's title, description, and recommendation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locale")]
    public LocaleInspector2OperationsApi? Locale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeExclusionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExclusionArns.ValueEquals(other.ExclusionArns)
            && Locale.ValueEquals(other.Locale)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExclusionArns);
        hash.AddValue(Locale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
