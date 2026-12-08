using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AmiScanModeConfiguration
{
    /// <summary>
    /// The scan mode that determines whether all AMIs are scanned or only those matching the specified tags.
    /// </summary>
    [JsonPropertyName("scanMode")]
    public required string ScanMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tag filters used to select which AMIs are scanned when using targeted scanning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<AmiTagFilter>? Tags { get; init; }

    /// <summary>
    /// Whether to exclude AMIs that are copies of other AMIs from scanning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludeCopiedAmis")]
    public bool? ExcludeCopiedAmis { get; init; }

    /// <summary>
    /// Whether to exclude AMIs created by Amazon Data Lifecycle Manager (DLM) backups from scanning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludeBackupDlmAmis")]
    public bool? ExcludeBackupDlmAmis { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AmiScanModeConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanMode.ValueEquals(other.ScanMode)
            && Tags.ValueEquals(other.Tags)
            && ExcludeCopiedAmis.ValueEquals(other.ExcludeCopiedAmis)
            && ExcludeBackupDlmAmis.ValueEquals(other.ExcludeBackupDlmAmis)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanMode);
        hash.AddValue(Tags);
        hash.AddValue(ExcludeCopiedAmis);
        hash.AddValue(ExcludeBackupDlmAmis);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
