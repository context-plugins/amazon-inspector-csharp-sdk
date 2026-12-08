using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodesecurityScanConfigurationBatchDisassociateRequest
{
    /// <summary>
    /// A list of code repositories to disassociate from the specified scan configuration.
    /// </summary>
    [JsonPropertyName("disassociateConfigurationRequests")]
    public required IReadOnlyList<DisassociateConfigurationRequest> DisassociateConfigurationRequests
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodesecurityScanConfigurationBatchDisassociateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisassociateConfigurationRequests.ValueEquals(other.DisassociateConfigurationRequests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisassociateConfigurationRequests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
