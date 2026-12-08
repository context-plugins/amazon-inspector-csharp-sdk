using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The enablement status of the connector, which indicates whether the connector is active and scanning resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnablementStatus>))]
public sealed class EnablementStatus : OpenStringEnum<EnablementStatus>
{
    private EnablementStatus(string value) : base(value)
    {
    }

    public static readonly EnablementStatus Enabled = new("ENABLED");

    public static readonly EnablementStatus PendingEnablement = new("PENDING_ENABLEMENT");

    public static readonly EnablementStatus FailedToEnable = new("FAILED_TO_ENABLE");

    public static readonly EnablementStatus PendingUpdate = new("PENDING_UPDATE");

    public static readonly EnablementStatus FailedToUpdate = new("FAILED_TO_UPDATE");

    public static readonly EnablementStatus PendingDeletion = new("PENDING_DELETION");

    public static readonly EnablementStatus Deleted = new("DELETED");

    public static readonly EnablementStatus FailedToDelete = new("FAILED_TO_DELETE");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onPendingEnablement,
        Func<TResult> onFailedToEnable,
        Func<TResult> onPendingUpdate,
        Func<TResult> onFailedToUpdate,
        Func<TResult> onPendingDeletion,
        Func<TResult> onDeleted,
        Func<TResult> onFailedToDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == PendingEnablement => onPendingEnablement(),
            _ when this == FailedToEnable => onFailedToEnable(),
            _ when this == PendingUpdate => onPendingUpdate(),
            _ when this == FailedToUpdate => onFailedToUpdate(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ when this == Deleted => onDeleted(),
            _ when this == FailedToDelete => onFailedToDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onPendingEnablement,
        Action onFailedToEnable,
        Action onPendingUpdate,
        Action onFailedToUpdate,
        Action onPendingDeletion,
        Action onDeleted,
        Action onFailedToDelete,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == PendingEnablement) onPendingEnablement();
        else if (this == FailedToEnable) onFailedToEnable();
        else if (this == PendingUpdate) onPendingUpdate();
        else if (this == FailedToUpdate) onFailedToUpdate();
        else if (this == PendingDeletion) onPendingDeletion();
        else if (this == Deleted) onDeleted();
        else if (this == FailedToDelete) onFailedToDelete();
        else otherwise(Value);
    }
}
