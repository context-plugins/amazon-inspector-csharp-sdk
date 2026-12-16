<!-- Generated file — do not edit; regenerated with the SDK. -->

# Scanning — operations

Accessor: `client.Scanning` · Source: `src/AmazonInspector/Api/Scanning.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### Disable2

- **Auth**: `options.Sigv4`
- **Signature**: `Disable2(Disable2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DisableResponse`
- **Result**: `Task<ApiResult<DisableResponse, Disable2Error>> Disable2AsResult(Disable2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<Disable2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Disable2Request` | `src/AmazonInspector/Requests/Scanning/Disable2Request.cs` |
| `DisableRequest` | `src/AmazonInspector/Models/DisableRequest.cs` |
| `DisableResponse` | `src/AmazonInspector/Models/DisableResponse.cs` |
| `Disable2Error` | `src/AmazonInspector/Errors/Disable2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### Enable2

- **Auth**: `options.Sigv4`
- **Signature**: `Enable2(Enable2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EnableResponse`
- **Result**: `Task<ApiResult<EnableResponse, Enable2Error>> Enable2AsResult(Enable2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<Enable2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `Enable2Request` | `src/AmazonInspector/Requests/Scanning/Enable2Request.cs` |
| `EnableRequest` | `src/AmazonInspector/Models/EnableRequest.cs` |
| `EnableResponse` | `src/AmazonInspector/Models/EnableResponse.cs` |
| `Enable2Error` | `src/AmazonInspector/Errors/Enable2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

