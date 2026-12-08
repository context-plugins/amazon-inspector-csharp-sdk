using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodeSnippetResult
{
    /// <summary>
    /// The ARN of a finding that the code snippet is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingArn")]
    public string? FindingArn { get; init; }

    /// <summary>
    /// The line number of the first line of a code snippet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startLine")]
    public int? StartLine { get; init; }

    /// <summary>
    /// The line number of the last line of a code snippet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endLine")]
    public int? EndLine { get; init; }

    /// <summary>
    /// Contains information on the retrieved code snippet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeSnippet")]
    public IReadOnlyList<CodeLine>? CodeSnippet { get; init; }

    /// <summary>
    /// Details of a suggested code fix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suggestedFixes")]
    public IReadOnlyList<SuggestedFix>? SuggestedFixes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodeSnippetResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingArn.ValueEquals(other.FindingArn)
            && StartLine.ValueEquals(other.StartLine)
            && EndLine.ValueEquals(other.EndLine)
            && CodeSnippet.ValueEquals(other.CodeSnippet)
            && SuggestedFixes.ValueEquals(other.SuggestedFixes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingArn);
        hash.AddValue(StartLine);
        hash.AddValue(EndLine);
        hash.AddValue(CodeSnippet);
        hash.AddValue(SuggestedFixes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
