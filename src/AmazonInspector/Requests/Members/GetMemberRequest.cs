using AmazonInspector.Models;

namespace AmazonInspector.Requests.Members;

/// <summary>
/// The inputs of the GetMember operation.
/// </summary>
public sealed record GetMemberRequest
{
    public MembersGetRequest? Body { get; init; }
}
