using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record BatchGetFreeTrialInfoResponse
{
    /// <summary>
    /// An array of objects that provide Amazon Inspector free trial details for each of the requested accounts.
    /// </summary>
    [JsonPropertyName("accounts")]
    public required IReadOnlyList<FreeTrialAccountInfo> Accounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of objects detailing any accounts that free trial data could not be returned for.
    /// </summary>
    [JsonPropertyName("failedAccounts")]
    public required IReadOnlyList<FreeTrialInfoError> FailedAccounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetFreeTrialInfoResponse? other)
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
