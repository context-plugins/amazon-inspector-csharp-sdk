using AmazonInspector.Models;

namespace AmazonInspector.Requests.Accountpermissions;

/// <summary>
/// The inputs of the ListAccountPermissions operation.
/// </summary>
public sealed record ListAccountPermissionsRequest
{
    public AccountpermissionsListRequest? Body { get; init; }
}
