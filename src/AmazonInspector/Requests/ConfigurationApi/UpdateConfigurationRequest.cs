using AmazonInspector.Models;

namespace AmazonInspector.Requests.ConfigurationApi;

/// <summary>
/// The inputs of the UpdateConfiguration operation.
/// </summary>
public sealed record UpdateConfigurationRequest
{
    public ConfigurationUpdateRequest? Body { get; init; }
}
