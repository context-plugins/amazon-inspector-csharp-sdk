<!-- Generated file — do not edit; regenerated with the SDK. -->

# FreetrialinfoApi — operations

Accessor: `client.FreetrialinfoApi` · Source: `src/AmazonInspector/Api/FreetrialinfoApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetFreeTrialInfo

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetFreeTrialInfo(BatchGetFreeTrialInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetFreeTrialInfoResponse`
- **Result**: `Task<ApiResult<BatchGetFreeTrialInfoResponse, BatchGetFreeTrialInfoError>> BatchGetFreeTrialInfoAsResult(BatchGetFreeTrialInfoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetFreeTrialInfoError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetFreeTrialInfoRequest` | `src/AmazonInspector/Requests/FreetrialinfoApi/BatchGetFreeTrialInfoRequest.cs` |
| `FreetrialinfoBatchgetRequest` | `src/AmazonInspector/Models/FreetrialinfoBatchgetRequest.cs` |
| `BatchGetFreeTrialInfoResponse` | `src/AmazonInspector/Models/BatchGetFreeTrialInfoResponse.cs` |
| `BatchGetFreeTrialInfoError` | `src/AmazonInspector/Errors/BatchGetFreeTrialInfoError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

