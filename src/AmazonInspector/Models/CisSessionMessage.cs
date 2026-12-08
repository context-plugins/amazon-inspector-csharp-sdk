using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisSessionMessage
{
    /// <summary>
    /// The rule ID for the CIS session message.
    /// </summary>
    [JsonPropertyName("ruleId")]
    public required string RuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the CIS session message.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusInspector2CissessionApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CIS rule details for the CIS session message.
    /// </summary>
    [JsonPropertyName("cisRuleDetails")]
    public required string CisRuleDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
