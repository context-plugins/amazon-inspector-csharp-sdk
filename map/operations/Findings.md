<!-- Generated file — do not edit; regenerated with the SDK. -->

# Findings — operations

Accessor: `client.Findings` · Source: `src/AmazonInspector/Api/Findings.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetFindingDetails

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetFindingDetails(BatchGetFindingDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetFindingDetailsResponse`
- **Result**: `Task<ApiResult<BatchGetFindingDetailsResponse, BatchGetFindingDetailsError>> BatchGetFindingDetailsAsResult(BatchGetFindingDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetFindingDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetFindingDetailsRequest` | `src/AmazonInspector/Requests/Findings/BatchGetFindingDetailsRequest.cs` |
| `FindingsDetailsBatchGetRequest` | `src/AmazonInspector/Models/FindingsDetailsBatchGetRequest.cs` |
| `BatchGetFindingDetailsResponse` | `src/AmazonInspector/Models/BatchGetFindingDetailsResponse.cs` |
| `BatchGetFindingDetailsError` | `src/AmazonInspector/Errors/BatchGetFindingDetailsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### DescribeFindings

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFindings(DescribeFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeFindingsError>> DescribeFindingsAsResult(DescribeFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFindingsOperationRequest` | `src/AmazonInspector/Requests/Findings/DescribeFindingsOperationRequest.cs` |
| `XAmzTargetInspector2FindingsApi` | `src/AmazonInspector/Models/Enums/XAmzTargetInspector2FindingsApi.cs` |
| `DescribeFindingsError` | `src/AmazonInspector/Errors/DescribeFindingsError.cs` |

### GetFindingsReportStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindingsReportStatus(GetFindingsReportStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetFindingsReportStatusResponse`
- **Result**: `Task<ApiResult<GetFindingsReportStatusResponse, GetFindingsReportStatusError>> GetFindingsReportStatusAsResult(GetFindingsReportStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindingsReportStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingsReportStatusRequest` | `src/AmazonInspector/Requests/Findings/GetFindingsReportStatusRequest.cs` |
| `ReportingStatusGetRequest` | `src/AmazonInspector/Models/ReportingStatusGetRequest.cs` |
| `GetFindingsReportStatusResponse` | `src/AmazonInspector/Models/GetFindingsReportStatusResponse.cs` |
| `GetFindingsReportStatusError` | `src/AmazonInspector/Errors/GetFindingsReportStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListFindingAggregations

- **Auth**: `options.Sigv4`
- **Signature**: `ListFindingAggregations(ListFindingAggregationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListFindingAggregationsResponse`
- **Result**: `Task<ApiResult<ListFindingAggregationsResponse, ListFindingAggregationsError>> ListFindingAggregationsAsResult(ListFindingAggregationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFindingAggregationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFindingAggregationsRequest` | `src/AmazonInspector/Requests/Findings/ListFindingAggregationsRequest.cs` |
| `FindingsAggregationListRequest` | `src/AmazonInspector/Models/FindingsAggregationListRequest.cs` |
| `ListFindingAggregationsResponse` | `src/AmazonInspector/Models/ListFindingAggregationsResponse.cs` |
| `ListFindingAggregationsError` | `src/AmazonInspector/Errors/ListFindingAggregationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListFindings

- **Auth**: `options.Sigv4`
- **Signature**: `ListFindings(ListFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListFindingsResponse`
- **Result**: `Task<ApiResult<ListFindingsResponse, ListFindingsError>> ListFindingsAsResult(ListFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFindingsOperationRequest` | `src/AmazonInspector/Requests/Findings/ListFindingsOperationRequest.cs` |
| `FindingsListRequest` | `src/AmazonInspector/Models/FindingsListRequest.cs` |
| `ListFindingsResponse` | `src/AmazonInspector/Models/ListFindingsResponse.cs` |
| `ListFindingsError` | `src/AmazonInspector/Errors/ListFindingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListFindingsInspector2FindingsApi

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListFindingsInspector2FindingsApi(ListFindingsInspector2FindingsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListFindingsInspector2FindingsApiError>> ListFindingsInspector2FindingsApiAsResult(ListFindingsInspector2FindingsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFindingsInspector2FindingsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFindingsInspector2FindingsApiRequest` | `src/AmazonInspector/Requests/Findings/ListFindingsInspector2FindingsApiRequest.cs` |
| `XAmzTargetListFindings` | `src/AmazonInspector/Models/Enums/XAmzTargetListFindings.cs` |
| `ListFindingsInspector2FindingsApiError` | `src/AmazonInspector/Errors/ListFindingsInspector2FindingsApiError.cs` |

