using AmazonInspector.Models;

namespace AmazonInspector.Requests.Ec2Deepinspectionconfiguration;

/// <summary>
/// The inputs of the UpdateEc2DeepInspectionConfiguration operation.
/// </summary>
public sealed record UpdateEc2DeepInspectionConfigurationRequest
{
    public Ec2DeepinspectionconfigurationUpdateRequest? Body { get; init; }
}
