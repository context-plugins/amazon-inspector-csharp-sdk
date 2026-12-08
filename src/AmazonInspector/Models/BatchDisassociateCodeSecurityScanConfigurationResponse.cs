using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record BatchDisassociateCodeSecurityScanConfigurationResponse
{
    /// <summary>
    /// Details of any code repositories that failed to be disassociated from the scan configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedAssociations")]
    public IReadOnlyList<FailedAssociationResult>? FailedAssociations { get; init; }

    /// <summary>
    /// Details of code repositories that were successfully disassociated from the scan configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfulAssociations")]
    public IReadOnlyList<SuccessfulAssociationResult>? SuccessfulAssociations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDisassociateCodeSecurityScanConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FailedAssociations.ValueEquals(other.FailedAssociations)
            && SuccessfulAssociations.ValueEquals(other.SuccessfulAssociations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FailedAssociations);
        hash.AddValue(SuccessfulAssociations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
