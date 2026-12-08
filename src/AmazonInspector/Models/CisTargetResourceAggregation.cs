using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisTargetResourceAggregation
{
    /// <summary>
    /// The scan ARN for the CIS target resource.
    /// </summary>
    [JsonPropertyName("scanArn")]
    public required string ScanArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the target resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetResourceId")]
    public string? TargetResourceId { get; init; }

    /// <summary>
    /// The account ID for the CIS target resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The tag for the target resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetResourceTags")]
    public IReadOnlyDictionary<string, JsonElement>? TargetResourceTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCounts")]
    public StatusCounts? StatusCounts { get; init; }

    /// <summary>
    /// The platform for the CIS target resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// The status of the target resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetStatus")]
    public TargetStatus? TargetStatus { get; init; }

    /// <summary>
    /// The reason for the target resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetStatusReason")]
    public TargetStatusReason? TargetStatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CisTargetResourceAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanArn.ValueEquals(other.ScanArn)
            && TargetResourceId.ValueEquals(other.TargetResourceId)
            && AccountId.ValueEquals(other.AccountId)
            && TargetResourceTags.ValueEquals(other.TargetResourceTags)
            && StatusCounts.ValueEquals(other.StatusCounts)
            && Platform.ValueEquals(other.Platform)
            && TargetStatus.ValueEquals(other.TargetStatus)
            && TargetStatusReason.ValueEquals(other.TargetStatusReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanArn);
        hash.AddValue(TargetResourceId);
        hash.AddValue(AccountId);
        hash.AddValue(TargetResourceTags);
        hash.AddValue(StatusCounts);
        hash.AddValue(Platform);
        hash.AddValue(TargetStatus);
        hash.AddValue(TargetStatusReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
