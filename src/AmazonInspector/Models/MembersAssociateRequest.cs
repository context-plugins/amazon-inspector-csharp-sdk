using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record MembersAssociateRequest
{
    /// <summary>
    /// The Amazon Web Services account ID of the member account to be associated.
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
