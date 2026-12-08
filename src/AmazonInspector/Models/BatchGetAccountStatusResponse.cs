using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record BatchGetAccountStatusResponse
{
    /// <summary>
    /// An array of objects that provide details on the status of Amazon Inspector for each of the requested accounts.
    /// </summary>
    [JsonPropertyName("accounts")]
    public required IReadOnlyList<AccountState> Accounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of objects detailing any accounts that failed to enable Amazon Inspector and why.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedAccounts")]
    public IReadOnlyList<FailedAccount>? FailedAccounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetAccountStatusResponse? other)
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
