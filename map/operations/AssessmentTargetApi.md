<!-- Generated file — do not edit; regenerated with the SDK. -->

# AssessmentTargetApi — operations

Accessor: `client.AssessmentTargetApi` · Source: `src/AmazonInspector/Api/AssessmentTargetApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAssessmentTarget

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateAssessmentTarget(CreateAssessmentTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateAssessmentTargetError>> CreateAssessmentTargetAsResult(CreateAssessmentTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAssessmentTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAssessmentTargetOperationRequest` | `src/AmazonInspector/Requests/AssessmentTargetApi/CreateAssessmentTargetOperationRequest.cs` |
| `XAmzTargetInspector2AssessmentTargetApi` | `src/AmazonInspector/Models/Enums/XAmzTargetInspector2AssessmentTargetApi.cs` |
| `CreateAssessmentTargetError` | `src/AmazonInspector/Errors/CreateAssessmentTargetError.cs` |

### DeleteAssessmentTarget

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssessmentTarget(DeleteAssessmentTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAssessmentTargetError>> DeleteAssessmentTargetAsResult(DeleteAssessmentTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssessmentTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssessmentTargetOperationRequest` | `src/AmazonInspector/Requests/AssessmentTargetApi/DeleteAssessmentTargetOperationRequest.cs` |
| `XAmzTargetDeleteAssessmentTarget` | `src/AmazonInspector/Models/Enums/XAmzTargetDeleteAssessmentTarget.cs` |
| `DeleteAssessmentTargetError` | `src/AmazonInspector/Errors/DeleteAssessmentTargetError.cs` |

### DescribeAssessmentTargets

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAssessmentTargets(DescribeAssessmentTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAssessmentTargetsError>> DescribeAssessmentTargetsAsResult(DescribeAssessmentTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssessmentTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssessmentTargetsOperationRequest` | `src/AmazonInspector/Requests/AssessmentTargetApi/DescribeAssessmentTargetsOperationRequest.cs` |
| `XAmzTargetDescribeAssessmentTargets` | `src/AmazonInspector/Models/Enums/XAmzTargetDescribeAssessmentTargets.cs` |
| `DescribeAssessmentTargetsError` | `src/AmazonInspector/Errors/DescribeAssessmentTargetsError.cs` |

### ListAssessmentTargets

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAssessmentTargets(ListAssessmentTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAssessmentTargetsError>> ListAssessmentTargetsAsResult(ListAssessmentTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssessmentTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssessmentTargetsOperationRequest` | `src/AmazonInspector/Requests/AssessmentTargetApi/ListAssessmentTargetsOperationRequest.cs` |
| `XAmzTargetListAssessmentTargets` | `src/AmazonInspector/Models/Enums/XAmzTargetListAssessmentTargets.cs` |
| `ListAssessmentTargetsError` | `src/AmazonInspector/Errors/ListAssessmentTargetsError.cs` |

### UpdateAssessmentTarget

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssessmentTarget(UpdateAssessmentTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateAssessmentTargetError>> UpdateAssessmentTargetAsResult(UpdateAssessmentTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssessmentTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssessmentTargetOperationRequest` | `src/AmazonInspector/Requests/AssessmentTargetApi/UpdateAssessmentTargetOperationRequest.cs` |
| `XAmzTargetUpdateAssessmentTarget` | `src/AmazonInspector/Models/Enums/XAmzTargetUpdateAssessmentTarget.cs` |
| `UpdateAssessmentTargetError` | `src/AmazonInspector/Errors/UpdateAssessmentTargetError.cs` |

