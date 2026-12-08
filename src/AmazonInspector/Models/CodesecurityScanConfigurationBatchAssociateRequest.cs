using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodesecurityScanConfigurationBatchAssociateRequest
{
    /// <summary>
    /// A list of code repositories to associate with the specified scan configuration.
    /// </summary>
    [JsonPropertyName("associateConfigurationRequests")]
    public required IReadOnlyList<AssociateConfigurationRequest> AssociateConfigurationRequests
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodesecurityScanConfigurationBatchAssociateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssociateConfigurationRequests.ValueEquals(other.AssociateConfigurationRequests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssociateConfigurationRequests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
