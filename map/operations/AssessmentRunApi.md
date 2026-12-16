<!-- Generated file — do not edit; regenerated with the SDK. -->

# AssessmentRunApi — operations

Accessor: `client.AssessmentRunApi` · Source: `src/AmazonInspector/Api/AssessmentRunApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAssessmentRun

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssessmentRun(DeleteAssessmentRunOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAssessmentRunError>> DeleteAssessmentRunAsResult(DeleteAssessmentRunOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssessmentRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssessmentRunOperationRequest` | `src/AmazonInspector/Requests/AssessmentRunApi/DeleteAssessmentRunOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonInspector/Models/Enums/XAmzTarget.cs` |
| `DeleteAssessmentRunError` | `src/AmazonInspector/Errors/DeleteAssessmentRunError.cs` |

### DescribeAssessmentRuns

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAssessmentRuns(DescribeAssessmentRunsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAssessmentRunsError>> DescribeAssessmentRunsAsResult(DescribeAssessmentRunsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssessmentRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssessmentRunsOperationRequest` | `src/AmazonInspector/Requests/AssessmentRunApi/DescribeAssessmentRunsOperationRequest.cs` |
| `XAmzTargetDescribeAssessmentRuns` | `src/AmazonInspector/Models/Enums/XAmzTargetDescribeAssessmentRuns.cs` |
| `DescribeAssessmentRunsError` | `src/AmazonInspector/Errors/DescribeAssessmentRunsError.cs` |

### ListAssessmentRuns

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAssessmentRuns(ListAssessmentRunsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAssessmentRunsError>> ListAssessmentRunsAsResult(ListAssessmentRunsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssessmentRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssessmentRunsOperationRequest` | `src/AmazonInspector/Requests/AssessmentRunApi/ListAssessmentRunsOperationRequest.cs` |
| `XAmzTargetListAssessmentRuns` | `src/AmazonInspector/Models/Enums/XAmzTargetListAssessmentRuns.cs` |
| `ListAssessmentRunsError` | `src/AmazonInspector/Errors/ListAssessmentRunsError.cs` |

### StartAssessmentRun

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartAssessmentRun(StartAssessmentRunOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartAssessmentRunError>> StartAssessmentRunAsResult(StartAssessmentRunOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartAssessmentRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAssessmentRunOperationRequest` | `src/AmazonInspector/Requests/AssessmentRunApi/StartAssessmentRunOperationRequest.cs` |
| `XAmzTargetStartAssessmentRun` | `src/AmazonInspector/Models/Enums/XAmzTargetStartAssessmentRun.cs` |
| `StartAssessmentRunError` | `src/AmazonInspector/Errors/StartAssessmentRunError.cs` |

### StopAssessmentRun

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StopAssessmentRun(StopAssessmentRunOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopAssessmentRunError>> StopAssessmentRunAsResult(StopAssessmentRunOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopAssessmentRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopAssessmentRunOperationRequest` | `src/AmazonInspector/Requests/AssessmentRunApi/StopAssessmentRunOperationRequest.cs` |
| `XAmzTargetStopAssessmentRun` | `src/AmazonInspector/Models/Enums/XAmzTargetStopAssessmentRun.cs` |
| `StopAssessmentRunError` | `src/AmazonInspector/Errors/StopAssessmentRunError.cs` |

