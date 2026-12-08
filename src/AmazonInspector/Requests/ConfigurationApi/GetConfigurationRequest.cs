using AmazonInspector.Models;

namespace AmazonInspector.Requests.ConfigurationApi;

/// <summary>
/// The inputs of the GetConfiguration operation.
/// </summary>
public sealed record GetConfigurationRequest
{
    public ConfigurationGetRequest? Body { get; init; }
}
