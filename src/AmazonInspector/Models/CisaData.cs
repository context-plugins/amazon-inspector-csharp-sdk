using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CisaData
{
    /// <summary>
    /// The date and time CISA added this vulnerability to their catalogue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateAdded")]
    public DateTimeOffset? DateAdded { get; init; }

    /// <summary>
    /// The date and time CISA expects a fix to have been provided vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateDue")]
    public DateTimeOffset? DateDue { get; init; }

    /// <summary>
    /// The remediation action recommended by CISA for this vulnerability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action")]
    public string? Action { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
