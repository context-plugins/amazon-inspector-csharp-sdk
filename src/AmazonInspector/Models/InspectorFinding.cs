using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record InspectorFinding
{
    /// <summary>
    /// The ARN that specifies the finding.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The schema version of this data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemaVersion")]
    public int? SchemaVersion { get; init; }

    /// <summary>
    /// The data element is set to "Inspector".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAttributes")]
    public InspectorServiceAttributes? ServiceAttributes { get; init; }

    /// <summary>
    /// The type of the host from which the finding is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetType")]
    public AssetType? AssetType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetAttributes")]
    public AssetAttributes? AssetAttributes { get; init; }

    /// <summary>
    /// The ID of the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The description of the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The recommendation for the finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendation")]
    public string? Recommendation { get; init; }

    /// <summary>
    /// The finding severity. Values can be set to High, Medium, Low, and Informational.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severity")]
    public Severity? Severity { get; init; }

    /// <summary>
    /// The numeric value of the finding severity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numericSeverity")]
    public double? NumericSeverity { get; init; }

    /// <summary>
    /// This data element is currently not used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidence")]
    public int? Confidence { get; init; }

    /// <summary>
    /// This data element is currently not used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indicatorOfCompromise")]
    public bool? IndicatorOfCompromise { get; init; }

    /// <summary>
    /// The system-defined attributes for the finding.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required IReadOnlyList<AttributeModel> Attributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user-defined attributes that are assigned to the finding.
    /// </summary>
    [JsonPropertyName("userAttributes")]
    public required IReadOnlyList<AttributeModel> UserAttributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the finding was generated.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The time when AddAttributesToFindings is called.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InspectorFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && SchemaVersion.ValueEquals(other.SchemaVersion)
            && Service.ValueEquals(other.Service)
            && ServiceAttributes.ValueEquals(other.ServiceAttributes)
            && AssetType.ValueEquals(other.AssetType)
            && AssetAttributes.ValueEquals(other.AssetAttributes)
            && Id.ValueEquals(other.Id)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Recommendation.ValueEquals(other.Recommendation)
            && Severity.ValueEquals(other.Severity)
            && NumericSeverity.ValueEquals(other.NumericSeverity)
            && Confidence.ValueEquals(other.Confidence)
            && IndicatorOfCompromise.ValueEquals(other.IndicatorOfCompromise)
            && Attributes.ValueEquals(other.Attributes)
            && UserAttributes.ValueEquals(other.UserAttributes)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(SchemaVersion);
        hash.AddValue(Service);
        hash.AddValue(ServiceAttributes);
        hash.AddValue(AssetType);
        hash.AddValue(AssetAttributes);
        hash.AddValue(Id);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Recommendation);
        hash.AddValue(Severity);
        hash.AddValue(NumericSeverity);
        hash.AddValue(Confidence);
        hash.AddValue(IndicatorOfCompromise);
        hash.AddValue(Attributes);
        hash.AddValue(UserAttributes);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
