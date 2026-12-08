using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record AssessmentRunNotification
{
    /// <summary>
    /// The date of the notification.
    /// </summary>
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// The event for which a notification is sent.
    /// </summary>
    [JsonPropertyName("event")]
    public required Event Event
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The message included in the notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// The Boolean value that specifies whether the notification represents an error.
    /// </summary>
    [JsonPropertyName("error")]
    public required bool Error { get; init; }

    /// <summary>
    /// The SNS topic to which the SNS notification is sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snsTopicArn")]
    public string? SnsTopicArn { get; init; }

    /// <summary>
    /// The status code of the SNS notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snsPublishStatusCode")]
    public SnsPublishStatusCode? SnsPublishStatusCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
