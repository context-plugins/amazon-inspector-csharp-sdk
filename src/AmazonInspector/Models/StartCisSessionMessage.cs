using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record StartCisSessionMessage
{
    /// <summary>
    /// The unique token that identifies the CIS session.
    /// </summary>
    [JsonPropertyName("sessionToken")]
    public required string SessionToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
