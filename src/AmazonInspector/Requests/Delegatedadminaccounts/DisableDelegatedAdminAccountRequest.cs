using AmazonInspector.Models;

namespace AmazonInspector.Requests.Delegatedadminaccounts;

/// <summary>
/// The inputs of the DisableDelegatedAdminAccount operation.
/// </summary>
public sealed record DisableDelegatedAdminAccountRequest
{
    public DelegatedadminaccountsDisableRequest? Body { get; init; }
}
