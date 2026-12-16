<!-- Generated file — do not edit; regenerated with the SDK. -->

# Disable — operations

Accessor: `client.Disable` · Source: `src/AmazonInspector/Api/Disable.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableInvoke

- **Auth**: `options.Sigv4`
- **Signature**: `DisableInvoke(DisableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DisableResponse`
- **Result**: `Task<ApiResult<DisableResponse, DisableError>> DisableInvokeAsResult(DisableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableOperationRequest` | `src/AmazonInspector/Requests/Disable/DisableOperationRequest.cs` |
| `DisableRequest` | `src/AmazonInspector/Models/DisableRequest.cs` |
| `DisableResponse` | `src/AmazonInspector/Models/DisableResponse.cs` |
| `DisableError` | `src/AmazonInspector/Errors/DisableError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

