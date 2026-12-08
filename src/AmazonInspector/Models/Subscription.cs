using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Subscription
{
    /// <summary>
    /// The ARN of the assessment template that is used during the event for which the SNS notification is sent.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the Amazon Simple Notification Service (SNS) topic to which the SNS notifications are sent.
    /// </summary>
    [JsonPropertyName("topicArn")]
    public required string TopicArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of existing event subscriptions.
    /// </summary>
    [JsonPropertyName("eventSubscriptions")]
    public required IReadOnlyList<EventSubscription> EventSubscriptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Subscription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceArn.ValueEquals(other.ResourceArn)
            && TopicArn.ValueEquals(other.TopicArn)
            && EventSubscriptions.ValueEquals(other.EventSubscriptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceArn);
        hash.AddValue(TopicArn);
        hash.AddValue(EventSubscriptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
