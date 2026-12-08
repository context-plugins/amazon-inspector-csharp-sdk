using AmazonInspector.Models;

namespace AmazonInspector.Requests.FreetrialinfoApi;

/// <summary>
/// The inputs of the BatchGetFreeTrialInfo operation.
/// </summary>
public sealed record BatchGetFreeTrialInfoRequest
{
    public FreetrialinfoBatchgetRequest? Body { get; init; }
}
