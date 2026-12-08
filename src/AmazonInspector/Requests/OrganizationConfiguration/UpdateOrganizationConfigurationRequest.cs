using AmazonInspector.Models;

namespace AmazonInspector.Requests.OrganizationConfiguration;

/// <summary>
/// The inputs of the UpdateOrganizationConfiguration operation.
/// </summary>
public sealed record UpdateOrganizationConfigurationRequest
{
    public UpdateOrganizationConfigurationResponse? Body { get; init; }
}
