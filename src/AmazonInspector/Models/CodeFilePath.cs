using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CodeFilePath
{
    /// <summary>
    /// The name of the file the code vulnerability was found in.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The file path to the code that a vulnerability was found in.
    /// </summary>
    [JsonPropertyName("filePath")]
    public required string FilePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The line number of the first line of code that a vulnerability was found in.
    /// </summary>
    [JsonPropertyName("startLine")]
    public required int StartLine { get; init; }

    /// <summary>
    /// The line number of the last line of code that a vulnerability was found in.
    /// </summary>
    [JsonPropertyName("endLine")]
    public required int EndLine { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
