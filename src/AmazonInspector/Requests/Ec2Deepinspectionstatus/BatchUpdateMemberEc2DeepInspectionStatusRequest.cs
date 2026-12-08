using AmazonInspector.Models;

namespace AmazonInspector.Requests.Ec2Deepinspectionstatus;

/// <summary>
/// The inputs of the BatchUpdateMemberEc2DeepInspectionStatus operation.
/// </summary>
public sealed record BatchUpdateMemberEc2DeepInspectionStatusRequest
{
    public Ec2DeepinspectionstatusMemberBatchUpdateRequest? Body { get; init; }
}
