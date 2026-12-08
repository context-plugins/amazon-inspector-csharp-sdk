using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record EventSubscription
{
    /// <summary>
    /// The event for which Amazon Simple Notification Service (SNS) notifications are sent.
    /// </summary>
    [JsonPropertyName("event")]
    public required EventInspector2OperationsApi Event
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which SubscribeToEvent is called.
    /// </summary>
    [JsonPropertyName("subscribedAt")]
    public required DateTimeOffset SubscribedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
