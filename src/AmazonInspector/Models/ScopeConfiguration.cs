using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record ScopeConfiguration
{
    /// <summary>
    /// The type of scope. Valid values are TENANT, which scans all resources in the Azure tenant, and SUBSCRIPTION, which scans only the resources in the specified Azure subscriptions.
    /// </summary>
    [JsonPropertyName("scopeType")]
    public required ScopeType ScopeType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of scope values. For subscription-level scope, these are Azure subscription IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeValues")]
    public IReadOnlyList<string>? ScopeValues { get; init; }

    /// <summary>
    /// The current state of the scope configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateInspector2ConnectorApi? State { get; init; }

    /// <summary>
    /// The reason for the current state of the scope configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateReason")]
    public string? StateReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScopeConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScopeType.ValueEquals(other.ScopeType)
            && ScopeValues.ValueEquals(other.ScopeValues)
            && State.ValueEquals(other.State)
            && StateReason.ValueEquals(other.StateReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScopeType);
        hash.AddValue(ScopeValues);
        hash.AddValue(State);
        hash.AddValue(StateReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
