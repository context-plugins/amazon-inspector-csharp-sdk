using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record GetCodeSecurityIntegrationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the code security integration.
    /// </summary>
    [JsonPropertyName("integrationArn")]
    public required string IntegrationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the code security integration.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of repository provider for the integration.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeEnum Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the code security integration.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusInspector2CodesecurityApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the current status of the code security integration.
    /// </summary>
    [JsonPropertyName("statusReason")]
    public required string StatusReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the code security integration was created.
    /// </summary>
    [JsonPropertyName("createdOn")]
    public required string CreatedOn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the code security integration was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdateOn")]
    public required string LastUpdateOn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL used to authorize the integration with the repository provider. This is only returned if reauthorization is required to fix a connection issue. Otherwise, it is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizationUrl")]
    public string? AuthorizationUrl { get; init; }

    /// <summary>
    /// The tags associated with the code security integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCodeSecurityIntegrationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IntegrationArn.ValueEquals(other.IntegrationArn)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && LastUpdateOn.ValueEquals(other.LastUpdateOn)
            && AuthorizationUrl.ValueEquals(other.AuthorizationUrl)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IntegrationArn);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(CreatedOn);
        hash.AddValue(LastUpdateOn);
        hash.AddValue(AuthorizationUrl);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
