<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ondemand — operations

Accessor: `client.Ondemand` · Source: `src/AmazonInspector/Api/Ondemand.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetOnDemandScanStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetOnDemandScanStatus(GetOnDemandScanStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetOnDemandScanStatusResponse`
- **Result**: `Task<ApiResult<GetOnDemandScanStatusResponse, GetOnDemandScanStatusError>> GetOnDemandScanStatusAsResult(GetOnDemandScanStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOnDemandScanStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOnDemandScanStatusRequest` | `src/AmazonInspector/Requests/Ondemand/GetOnDemandScanStatusRequest.cs` |
| `OndemandScanStatusRequest` | `src/AmazonInspector/Models/OndemandScanStatusRequest.cs` |
| `GetOnDemandScanStatusResponse` | `src/AmazonInspector/Models/GetOnDemandScanStatusResponse.cs` |
| `GetOnDemandScanStatusError` | `src/AmazonInspector/Errors/GetOnDemandScanStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListOnDemandScans

- **Auth**: `options.Sigv4`
- **Signature**: `ListOnDemandScans(ListOnDemandScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListOnDemandScansResponse`
- **Result**: `Task<ApiResult<ListOnDemandScansResponse, ListOnDemandScansError>> ListOnDemandScansAsResult(ListOnDemandScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOnDemandScansError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOnDemandScansRequest` | `src/AmazonInspector/Requests/Ondemand/ListOnDemandScansRequest.cs` |
| `OndemandScansRequest` | `src/AmazonInspector/Models/OndemandScansRequest.cs` |
| `ListOnDemandScansResponse` | `src/AmazonInspector/Models/ListOnDemandScansResponse.cs` |
| `ListOnDemandScansError` | `src/AmazonInspector/Errors/ListOnDemandScansError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### StartOnDemandScan

- **Auth**: `options.Sigv4`
- **Signature**: `StartOnDemandScan(StartOnDemandScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartOnDemandScanResponse`
- **Result**: `Task<ApiResult<StartOnDemandScanResponse, StartOnDemandScanError>> StartOnDemandScanAsResult(StartOnDemandScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartOnDemandScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartOnDemandScanRequest` | `src/AmazonInspector/Requests/Ondemand/StartOnDemandScanRequest.cs` |
| `OndemandScanRequest` | `src/AmazonInspector/Models/OndemandScanRequest.cs` |
| `StartOnDemandScanResponse` | `src/AmazonInspector/Models/StartOnDemandScanResponse.cs` |
| `StartOnDemandScanError` | `src/AmazonInspector/Errors/StartOnDemandScanError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

