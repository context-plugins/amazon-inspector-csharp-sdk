using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record SubscribeToEventRequest
{
    /// <summary>
    /// The ARN of the assessment template that is used during the event for which you want to receive SNS notifications.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The event for which you want to receive SNS notifications.
    /// </summary>
    [JsonPropertyName("event")]
    public required EventSubscribeToEventRequest Event
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the SNS topic to which the SNS notifications are sent.
    /// </summary>
    [JsonPropertyName("topicArn")]
    public required string TopicArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
