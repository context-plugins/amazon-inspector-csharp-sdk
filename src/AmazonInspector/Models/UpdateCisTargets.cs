using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record UpdateCisTargets
{
    /// <summary>
    /// The target account ids.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountIds")]
    public IReadOnlyList<string>? AccountIds { get; init; }

    /// <summary>
    /// The target resource tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetResourceTags")]
    public IReadOnlyDictionary<string, JsonElement>? TargetResourceTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateCisTargets? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountIds.ValueEquals(other.AccountIds)
            && TargetResourceTags.ValueEquals(other.TargetResourceTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountIds);
        hash.AddValue(TargetResourceTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
