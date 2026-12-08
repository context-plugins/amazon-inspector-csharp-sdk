using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The security level for the scan configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LevelInspector2CodesecurityApi>))]
public sealed class LevelInspector2CodesecurityApi : OpenStringEnum<LevelInspector2CodesecurityApi>
{
    private LevelInspector2CodesecurityApi(string value) : base(value)
    {
    }

    public static readonly LevelInspector2CodesecurityApi Organization = new("ORGANIZATION");

    public static readonly LevelInspector2CodesecurityApi Account = new("ACCOUNT");

    public TResult Match<TResult>(Func<TResult> onOrganization,
        Func<TResult> onAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Organization => onOrganization(),
            _ when this == Account => onAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onOrganization, Action onAccount, Action<string> otherwise)
    {
        if (this == Organization) onOrganization();
        else if (this == Account) onAccount();
        else otherwise(Value);
    }
}
