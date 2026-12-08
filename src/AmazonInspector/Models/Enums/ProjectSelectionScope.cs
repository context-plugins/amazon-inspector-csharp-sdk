using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The scope of projects to be selected for scanning within the integrated repositories. Setting the value to ALL applies the scope settings to all existing and future projects imported into Amazon Inspector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProjectSelectionScope>))]
public sealed class ProjectSelectionScope : OpenStringEnum<ProjectSelectionScope>
{
    private ProjectSelectionScope(string value) : base(value)
    {
    }

    public static readonly ProjectSelectionScope All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action<string> otherwise)
    {
        if (this == All) onAll();
        else otherwise(Value);
    }
}
