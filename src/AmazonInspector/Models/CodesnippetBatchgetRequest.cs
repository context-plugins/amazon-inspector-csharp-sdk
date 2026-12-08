using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodesnippetBatchgetRequest
{
    /// <summary>
    /// An array of finding ARNs for the findings you want to retrieve code snippets from.
    /// </summary>
    [JsonPropertyName("findingArns")]
    public required IReadOnlyList<string> FindingArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodesnippetBatchgetRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingArns.ValueEquals(other.FindingArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
