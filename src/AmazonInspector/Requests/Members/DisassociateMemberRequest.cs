using AmazonInspector.Models;

namespace AmazonInspector.Requests.Members;

/// <summary>
/// The inputs of the DisassociateMember operation.
/// </summary>
public sealed record DisassociateMemberRequest
{
    public MembersDisassociateRequest? Body { get; init; }
}
