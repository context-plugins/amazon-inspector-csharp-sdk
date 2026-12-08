using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The CIS scans sort order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortOrderCisScanListRequest>))]
public sealed class SortOrderCisScanListRequest : OpenStringEnum<SortOrderCisScanListRequest>
{
    private SortOrderCisScanListRequest(string value) : base(value)
    {
    }

    public static readonly SortOrderCisScanListRequest Asc = new("ASC");

    public static readonly SortOrderCisScanListRequest Desc = new("DESC");

    public TResult Match<TResult>(Func<TResult> onAsc, Func<TResult> onDesc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Asc => onAsc(),
            _ when this == Desc => onDesc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsc, Action onDesc, Action<string> otherwise)
    {
        if (this == Asc) onAsc();
        else if (this == Desc) onDesc();
        else otherwise(Value);
    }
}
