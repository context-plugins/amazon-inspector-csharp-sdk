using AmazonInspector.Models;

namespace AmazonInspector.Requests.Delegatedadminaccounts;

/// <summary>
/// The inputs of the ListDelegatedAdminAccounts operation.
/// </summary>
public sealed record ListDelegatedAdminAccountsRequest
{
    public DelegatedadminaccountsListRequest? Body { get; init; }
}
