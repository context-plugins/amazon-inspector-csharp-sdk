<!-- Generated file — do not edit; regenerated with the SDK. -->

# Encryptionkey — operations

Accessor: `client.Encryptionkey` · Source: `src/AmazonInspector/Api/Encryptionkey.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetEncryptionKey

- **Auth**: `options.Sigv4`
- **Signature**: `GetEncryptionKey(GetEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ScanType`, `ResourceType`
- **Query params (wire ← C#)**: `scanType` ← `ScanType`, `resourceType` ← `ResourceType`
- **Returns**: `GetEncryptionKeyResponse`
- **Result**: `Task<ApiResult<GetEncryptionKeyResponse, GetEncryptionKeyError>> GetEncryptionKeyAsResult(GetEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEncryptionKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEncryptionKeyRequest` | `src/AmazonInspector/Requests/Encryptionkey/GetEncryptionKeyRequest.cs` |
| `GetEncryptionKeyResponse` | `src/AmazonInspector/Models/GetEncryptionKeyResponse.cs` |
| `GetEncryptionKeyError` | `src/AmazonInspector/Errors/GetEncryptionKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ResetEncryptionKey

- **Auth**: `options.Sigv4`
- **Signature**: `ResetEncryptionKey(ResetEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ResetEncryptionKeyError>> ResetEncryptionKeyAsResult(ResetEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetEncryptionKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetEncryptionKeyRequest` | `src/AmazonInspector/Requests/Encryptionkey/ResetEncryptionKeyRequest.cs` |
| `EncryptionkeyResetRequest` | `src/AmazonInspector/Models/EncryptionkeyResetRequest.cs` |
| `ResetEncryptionKeyError` | `src/AmazonInspector/Errors/ResetEncryptionKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### UpdateEncryptionKey

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEncryptionKey(UpdateEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateEncryptionKeyError>> UpdateEncryptionKeyAsResult(UpdateEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEncryptionKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEncryptionKeyRequest` | `src/AmazonInspector/Requests/Encryptionkey/UpdateEncryptionKeyRequest.cs` |
| `EncryptionkeyUpdateRequest` | `src/AmazonInspector/Models/EncryptionkeyUpdateRequest.cs` |
| `UpdateEncryptionKeyError` | `src/AmazonInspector/Errors/UpdateEncryptionKeyError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

