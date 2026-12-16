<!-- Generated file — do not edit; regenerated with the SDK. -->

# Enable — operations

Accessor: `client.Enable` · Source: `src/AmazonInspector/Api/Enable.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EnableInvoke

- **Auth**: `options.Sigv4`
- **Signature**: `EnableInvoke(EnableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EnableResponse`
- **Result**: `Task<ApiResult<EnableResponse, EnableError>> EnableInvokeAsResult(EnableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableOperationRequest` | `src/AmazonInspector/Requests/Enable/EnableOperationRequest.cs` |
| `EnableRequest` | `src/AmazonInspector/Models/EnableRequest.cs` |
| `EnableResponse` | `src/AmazonInspector/Models/EnableResponse.cs` |
| `EnableError` | `src/AmazonInspector/Errors/EnableError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

