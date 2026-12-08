using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the RegisterCrossAccountAccessRole operation.
/// </summary>
public sealed record RegisterCrossAccountAccessRoleOperationRequest
{
    public required XAmzTargetRegisterCrossAccountAccessRole XAmzTarget { get; init; }
}
