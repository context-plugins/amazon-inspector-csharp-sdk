using AmazonInspector.Models;

namespace AmazonInspector.Requests.Encryptionkey;

/// <summary>
/// The inputs of the UpdateEncryptionKey operation.
/// </summary>
public sealed record UpdateEncryptionKeyRequest
{
    public EncryptionkeyUpdateRequest? Body { get; init; }
}
