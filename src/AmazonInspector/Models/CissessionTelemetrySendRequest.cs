using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CissessionTelemetrySendRequest
{
    /// <summary>
    /// A unique identifier for the scan job.
    /// </summary>
    [JsonPropertyName("scanJobId")]
    public required string ScanJobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique token that identifies the CIS session.
    /// </summary>
    [JsonPropertyName("sessionToken")]
    public required string SessionToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CIS session telemetry messages.
    /// </summary>
    [JsonPropertyName("messages")]
    public required IReadOnlyList<CisSessionMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CissessionTelemetrySendRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanJobId.ValueEquals(other.ScanJobId)
            && SessionToken.ValueEquals(other.SessionToken)
            && Messages.ValueEquals(other.Messages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanJobId);
        hash.AddValue(SessionToken);
        hash.AddValue(Messages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
