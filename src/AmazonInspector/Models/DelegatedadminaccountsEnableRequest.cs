using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record DelegatedadminaccountsEnableRequest
{
    /// <summary>
    /// The Amazon Web Services account ID of the Amazon Inspector delegated administrator.
    /// </summary>
    [JsonPropertyName("delegatedAdminAccountId")]
    public required string DelegatedAdminAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The idempotency token for the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
