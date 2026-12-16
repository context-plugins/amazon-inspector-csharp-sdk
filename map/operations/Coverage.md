<!-- Generated file — do not edit; regenerated with the SDK. -->

# Coverage — operations

Accessor: `client.Coverage` · Source: `src/AmazonInspector/Api/Coverage.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListCoverage

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoverage(ListCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCoverageResponse`
- **Result**: `Task<ApiResult<ListCoverageResponse, ListCoverageError>> ListCoverageAsResult(ListCoverageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoverageError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoverageRequest` | `src/AmazonInspector/Requests/Coverage/ListCoverageRequest.cs` |
| `CoverageListRequest` | `src/AmazonInspector/Models/CoverageListRequest.cs` |
| `ListCoverageResponse` | `src/AmazonInspector/Models/ListCoverageResponse.cs` |
| `ListCoverageError` | `src/AmazonInspector/Errors/ListCoverageError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListCoverageStatistics

- **Auth**: `options.Sigv4`
- **Signature**: `ListCoverageStatistics(ListCoverageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCoverageStatisticsResponse`
- **Result**: `Task<ApiResult<ListCoverageStatisticsResponse, ListCoverageStatisticsError>> ListCoverageStatisticsAsResult(ListCoverageStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCoverageStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCoverageStatisticsRequest` | `src/AmazonInspector/Requests/Coverage/ListCoverageStatisticsRequest.cs` |
| `CoverageStatisticsListRequest` | `src/AmazonInspector/Models/CoverageStatisticsListRequest.cs` |
| `ListCoverageStatisticsResponse` | `src/AmazonInspector/Models/ListCoverageStatisticsResponse.cs` |
| `ListCoverageStatisticsError` | `src/AmazonInspector/Errors/ListCoverageStatisticsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

