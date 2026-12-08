using AmazonInspector.Models;

namespace AmazonInspector.Requests.Delegatedadminaccounts;

/// <summary>
/// The inputs of the EnableDelegatedAdminAccount operation.
/// </summary>
public sealed record EnableDelegatedAdminAccountRequest
{
    public DelegatedadminaccountsEnableRequest? Body { get; init; }
}
