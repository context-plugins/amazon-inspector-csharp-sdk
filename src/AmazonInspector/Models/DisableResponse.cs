using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record DisableResponse
{
    /// <summary>
    /// Information on the accounts that have had Amazon Inspector scans successfully disabled. Details are provided for each account.
    /// </summary>
    [JsonPropertyName("accounts")]
    public required IReadOnlyList<Account> Accounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information on any accounts for which Amazon Inspector scans could not be disabled. Details are provided for each account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedAccounts")]
    public IReadOnlyList<FailedAccount>? FailedAccounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisableResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Accounts.ValueEquals(other.Accounts)
            && FailedAccounts.ValueEquals(other.FailedAccounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Accounts);
        hash.AddValue(FailedAccounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
