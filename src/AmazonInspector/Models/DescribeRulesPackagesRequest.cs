using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record DescribeRulesPackagesRequest
{
    /// <summary>
    /// The ARN that specifies the rules package that you want to describe.
    /// </summary>
    [JsonPropertyName("rulesPackageArns")]
    public required IReadOnlyList<string> RulesPackageArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The locale that you want to translate a rules package description into.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locale")]
    public LocaleDescribeRulesPackagesRequest? Locale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeRulesPackagesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RulesPackageArns.ValueEquals(other.RulesPackageArns)
            && Locale.ValueEquals(other.Locale)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RulesPackageArns);
        hash.AddValue(Locale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
