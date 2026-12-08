using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record DescribeFindingsRequest
{
    /// <summary>
    /// The ARN that specifies the finding that you want to describe.
    /// </summary>
    [JsonPropertyName("findingArns")]
    public required IReadOnlyList<string> FindingArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The locale into which you want to translate a finding description, recommendation, and the short description that identifies the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locale")]
    public Locale? Locale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeFindingsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingArns.ValueEquals(other.FindingArns)
            && Locale.ValueEquals(other.Locale)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingArns);
        hash.AddValue(Locale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
