using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record EnableDelegatedAdminAccountResponse
{
    /// <summary>
    /// The Amazon Web Services account ID of the successfully Amazon Inspector delegated administrator.
    /// </summary>
    [JsonPropertyName("delegatedAdminAccountId")]
    public required string DelegatedAdminAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
