using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record InvalidCrossAccountRoleExceptionError
{
    /// <summary>
    /// Details of the exception error.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Code that indicates the type of error that is generated.
    /// </summary>
    [JsonPropertyName("errorCode")]
    public required ErrorCodeRoledoesnotexistorinvalidtrustrelationship ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// You can immediately retry your request.
    /// </summary>
    [JsonPropertyName("canRetry")]
    public required bool CanRetry { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
