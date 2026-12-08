using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record BatchGetMemberEc2DeepInspectionStatusResponse
{
    /// <summary>
    /// An array of objects that provide details on the activation status of Amazon Inspector deep inspection for each of the requested accounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountIds")]
    public IReadOnlyList<MemberAccountEc2DeepInspectionStatusState>? AccountIds { get; init; }

    /// <summary>
    /// An array of objects that provide details on any accounts that failed to activate Amazon Inspector deep inspection and why.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedAccountIds")]
    public IReadOnlyList<FailedMemberAccountEc2DeepInspectionStatusState>? FailedAccountIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetMemberEc2DeepInspectionStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountIds.ValueEquals(other.AccountIds)
            && FailedAccountIds.ValueEquals(other.FailedAccountIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountIds);
        hash.AddValue(FailedAccountIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
