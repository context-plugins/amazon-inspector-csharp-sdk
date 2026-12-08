namespace AmazonInspector.Requests.Encryptionkey;

/// <summary>
/// The inputs of the GetEncryptionKey operation.
/// </summary>
public sealed record GetEncryptionKeyRequest
{
    /// <summary>
    /// The scan type the key encrypts.
    /// </summary>
    public required string ScanType { get; init; }

    /// <summary>
    /// The resource type the key encrypts.
    /// </summary>
    public required string ResourceType { get; init; }
}
