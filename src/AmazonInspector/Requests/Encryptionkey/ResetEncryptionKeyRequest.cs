using AmazonInspector.Models;

namespace AmazonInspector.Requests.Encryptionkey;

/// <summary>
/// The inputs of the ResetEncryptionKey operation.
/// </summary>
public sealed record ResetEncryptionKeyRequest
{
    public EncryptionkeyResetRequest? Body { get; init; }
}
