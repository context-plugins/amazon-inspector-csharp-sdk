using AmazonInspector.Models;

namespace AmazonInspector.Requests.Ec2Deepinspectionconfiguration;

/// <summary>
/// The inputs of the UpdateOrgEc2DeepInspectionConfiguration operation.
/// </summary>
public sealed record UpdateOrgEc2DeepInspectionConfigurationRequest
{
    public Ec2DeepinspectionconfigurationOrgUpdateRequest? Body { get; init; }
}
