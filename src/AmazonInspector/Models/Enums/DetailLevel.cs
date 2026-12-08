using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The detail applied to the CIS scan.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DetailLevel>))]
public sealed class DetailLevel : OpenStringEnum<DetailLevel>
{
    private DetailLevel(string value) : base(value)
    {
    }

    public static readonly DetailLevel Organization = new("ORGANIZATION");

    public static readonly DetailLevel Member = new("MEMBER");

    public TResult Match<TResult>(Func<TResult> onOrganization,
        Func<TResult> onMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Organization => onOrganization(),
            _ when this == Member => onMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onOrganization, Action onMember, Action<string> otherwise)
    {
        if (this == Organization) onOrganization();
        else if (this == Member) onMember();
        else otherwise(Value);
    }
}
