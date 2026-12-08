using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record Schedule
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oneTime")]
    public IReadOnlyDictionary<string, JsonElement>? OneTime
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daily")]
    public DailySchedule? Daily { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("weekly")]
    public WeeklySchedule? Weekly { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monthly")]
    public MonthlySchedule? Monthly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Schedule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OneTime.ValueEquals(other.OneTime)
            && Daily.ValueEquals(other.Daily)
            && Weekly.ValueEquals(other.Weekly)
            && Monthly.ValueEquals(other.Monthly)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OneTime);
        hash.AddValue(Daily);
        hash.AddValue(Weekly);
        hash.AddValue(Monthly);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
