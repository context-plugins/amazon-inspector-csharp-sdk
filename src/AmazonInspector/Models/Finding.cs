using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record Finding
{
    /// <summary>
    /// The Amazon Resource Number (ARN) of the finding.
    /// </summary>
    [JsonPropertyName("findingArn")]
    public required string FindingArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID associated with the finding.
    /// </summary>
    [JsonPropertyName("awsAccountId")]
    public required string AwsAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the finding. The type value determines the valid values for resource in your request. For more information, see Finding types in the Amazon Inspector user guide.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the finding.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The title of the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("remediation")]
    public required Remediation Remediation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The severity of the finding. UNTRIAGED applies to PACKAGE_VULNERABILITY type findings that the vendor has not assigned a severity yet. For more information, see Severity levels for findings in the Amazon Inspector user guide.
    /// </summary>
    [JsonPropertyName("severity")]
    public required string Severity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the finding was first observed.
    /// </summary>
    [JsonPropertyName("firstObservedAt")]
    public required DateTimeOffset FirstObservedAt { get; init; }

    /// <summary>
    /// The date and time the finding was last observed. This timestamp for this field remains unchanged until a finding is updated.
    /// </summary>
    [JsonPropertyName("lastObservedAt")]
    public required DateTimeOffset LastObservedAt { get; init; }

    /// <summary>
    /// The date and time the finding was last updated at.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The status of the finding.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Contains information on the resources involved in a finding. The resource value determines the valid values for type in your request. For more information, see Finding types in the Amazon Inspector user guide.
    /// </summary>
    [JsonPropertyName("resources")]
    public required IReadOnlyList<Resource> Resources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Inspector score given to the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inspectorScore")]
    public double? InspectorScore { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inspectorScoreDetails")]
    public InspectorScoreDetails? InspectorScoreDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkReachabilityDetails")]
    public NetworkReachabilityDetails? NetworkReachabilityDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("packageVulnerabilityDetails")]
    public PackageVulnerabilityDetails? PackageVulnerabilityDetails { get; init; }

    /// <summary>
    /// Details on whether a fix is available through a version update. This value can be YES, NO, or PARTIAL. A PARTIAL fix means that some, but not all, of the packages identified in the finding have fixes available through updated versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fixAvailable")]
    public string? FixAvailable { get; init; }

    /// <summary>
    /// If a finding discovered in your environment has an exploit available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exploitAvailable")]
    public string? ExploitAvailable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exploitabilityDetails")]
    public ExploitabilityDetails? ExploitabilityDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeVulnerabilityDetails")]
    public CodeVulnerabilityDetails? CodeVulnerabilityDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("epss")]
    public EpssDetails? Epss { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Finding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingArn.ValueEquals(other.FindingArn)
            && AwsAccountId.ValueEquals(other.AwsAccountId)
            && Type.ValueEquals(other.Type)
            && Description.ValueEquals(other.Description)
            && Title.ValueEquals(other.Title)
            && Remediation.ValueEquals(other.Remediation)
            && Severity.ValueEquals(other.Severity)
            && FirstObservedAt.ValueEquals(other.FirstObservedAt)
            && LastObservedAt.ValueEquals(other.LastObservedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Status.ValueEquals(other.Status)
            && Resources.ValueEquals(other.Resources)
            && InspectorScore.ValueEquals(other.InspectorScore)
            && InspectorScoreDetails.ValueEquals(other.InspectorScoreDetails)
            && NetworkReachabilityDetails.ValueEquals(other.NetworkReachabilityDetails)
            && PackageVulnerabilityDetails.ValueEquals(other.PackageVulnerabilityDetails)
            && FixAvailable.ValueEquals(other.FixAvailable)
            && ExploitAvailable.ValueEquals(other.ExploitAvailable)
            && ExploitabilityDetails.ValueEquals(other.ExploitabilityDetails)
            && CodeVulnerabilityDetails.ValueEquals(other.CodeVulnerabilityDetails)
            && Epss.ValueEquals(other.Epss)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingArn);
        hash.AddValue(AwsAccountId);
        hash.AddValue(Type);
        hash.AddValue(Description);
        hash.AddValue(Title);
        hash.AddValue(Remediation);
        hash.AddValue(Severity);
        hash.AddValue(FirstObservedAt);
        hash.AddValue(LastObservedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Status);
        hash.AddValue(Resources);
        hash.AddValue(InspectorScore);
        hash.AddValue(InspectorScoreDetails);
        hash.AddValue(NetworkReachabilityDetails);
        hash.AddValue(PackageVulnerabilityDetails);
        hash.AddValue(FixAvailable);
        hash.AddValue(ExploitAvailable);
        hash.AddValue(ExploitabilityDetails);
        hash.AddValue(CodeVulnerabilityDetails);
        hash.AddValue(Epss);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
