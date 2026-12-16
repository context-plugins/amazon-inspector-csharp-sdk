<!-- Generated file — do not edit; regenerated with the SDK. -->

# StatusApi — operations

Accessor: `client.StatusApi` · Source: `src/AmazonInspector/Api/StatusApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetAccountStatus

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetAccountStatus(BatchGetAccountStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetAccountStatusResponse`
- **Result**: `Task<ApiResult<BatchGetAccountStatusResponse, BatchGetAccountStatusError>> BatchGetAccountStatusAsResult(BatchGetAccountStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetAccountStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetAccountStatusRequest` | `src/AmazonInspector/Requests/StatusApi/BatchGetAccountStatusRequest.cs` |
| `StatusBatchGetRequest` | `src/AmazonInspector/Models/StatusBatchGetRequest.cs` |
| `BatchGetAccountStatusResponse` | `src/AmazonInspector/Models/BatchGetAccountStatusResponse.cs` |
| `BatchGetAccountStatusError` | `src/AmazonInspector/Errors/BatchGetAccountStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

