<!-- Generated file — do not edit; regenerated with the SDK. -->

# AssessmentTemplateApi — operations

Accessor: `client.AssessmentTemplateApi` · Source: `src/AmazonInspector/Api/AssessmentTemplateApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAssessmentTemplate

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateAssessmentTemplate(CreateAssessmentTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateAssessmentTemplateError>> CreateAssessmentTemplateAsResult(CreateAssessmentTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAssessmentTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAssessmentTemplateOperationRequest` | `src/AmazonInspector/Requests/AssessmentTemplateApi/CreateAssessmentTemplateOperationRequest.cs` |
| `XAmzTargetInspector2AssessmentTemplateApi` | `src/AmazonInspector/Models/Enums/XAmzTargetInspector2AssessmentTemplateApi.cs` |
| `CreateAssessmentTemplateError` | `src/AmazonInspector/Errors/CreateAssessmentTemplateError.cs` |

### DeleteAssessmentTemplate

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssessmentTemplate(DeleteAssessmentTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAssessmentTemplateError>> DeleteAssessmentTemplateAsResult(DeleteAssessmentTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssessmentTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssessmentTemplateOperationRequest` | `src/AmazonInspector/Requests/AssessmentTemplateApi/DeleteAssessmentTemplateOperationRequest.cs` |
| `XAmzTargetDeleteAssessmentTemplate` | `src/AmazonInspector/Models/Enums/XAmzTargetDeleteAssessmentTemplate.cs` |
| `DeleteAssessmentTemplateError` | `src/AmazonInspector/Errors/DeleteAssessmentTemplateError.cs` |

### DescribeAssessmentTemplates

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAssessmentTemplates(DescribeAssessmentTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAssessmentTemplatesError>> DescribeAssessmentTemplatesAsResult(DescribeAssessmentTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAssessmentTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAssessmentTemplatesOperationRequest` | `src/AmazonInspector/Requests/AssessmentTemplateApi/DescribeAssessmentTemplatesOperationRequest.cs` |
| `XAmzTargetDescribeAssessmentTemplates` | `src/AmazonInspector/Models/Enums/XAmzTargetDescribeAssessmentTemplates.cs` |
| `DescribeAssessmentTemplatesError` | `src/AmazonInspector/Errors/DescribeAssessmentTemplatesError.cs` |

### ListAssessmentTemplates

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAssessmentTemplates(ListAssessmentTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAssessmentTemplatesError>> ListAssessmentTemplatesAsResult(ListAssessmentTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssessmentTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssessmentTemplatesOperationRequest` | `src/AmazonInspector/Requests/AssessmentTemplateApi/ListAssessmentTemplatesOperationRequest.cs` |
| `XAmzTargetListAssessmentTemplates` | `src/AmazonInspector/Models/Enums/XAmzTargetListAssessmentTemplates.cs` |
| `ListAssessmentTemplatesError` | `src/AmazonInspector/Errors/ListAssessmentTemplatesError.cs` |

