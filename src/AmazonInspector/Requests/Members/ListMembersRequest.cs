using AmazonInspector.Models;

namespace AmazonInspector.Requests.Members;

/// <summary>
/// The inputs of the ListMembers operation.
/// </summary>
public sealed record ListMembersRequest
{
    public MembersListRequest? Body { get; init; }
}
