using AmazonInspector.Models;

namespace AmazonInspector.Requests.Members;

/// <summary>
/// The inputs of the AssociateMember operation.
/// </summary>
public sealed record AssociateMemberRequest
{
    public MembersAssociateRequest? Body { get; init; }
}
