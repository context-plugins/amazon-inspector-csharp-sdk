using AmazonInspector.Models;

namespace AmazonInspector.Requests.Ec2Deepinspectionstatus;

/// <summary>
/// The inputs of the BatchGetMemberEc2DeepInspectionStatus operation.
/// </summary>
public sealed record BatchGetMemberEc2DeepInspectionStatusRequest
{
    public Ec2DeepinspectionstatusMemberBatchGetRequest? Body { get; init; }
}
