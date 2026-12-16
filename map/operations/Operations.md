<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonInspector/Api/Operations.cs` · 23 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddAttributesToFindings

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddAttributesToFindings(AddAttributesToFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddAttributesToFindingsError>> AddAttributesToFindingsAsResult(AddAttributesToFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddAttributesToFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddAttributesToFindingsOperationRequest` | `src/AmazonInspector/Requests/Operations/AddAttributesToFindingsOperationRequest.cs` |
| `XAmzTargetAddAttributesToFindings` | `src/AmazonInspector/Models/Enums/XAmzTargetAddAttributesToFindings.cs` |
| `AddAttributesToFindingsError` | `src/AmazonInspector/Errors/AddAttributesToFindingsError.cs` |

### CreateExclusionsPreview

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateExclusionsPreview(CreateExclusionsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateExclusionsPreviewError>> CreateExclusionsPreviewAsResult(CreateExclusionsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateExclusionsPreviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateExclusionsPreviewOperationRequest` | `src/AmazonInspector/Requests/Operations/CreateExclusionsPreviewOperationRequest.cs` |
| `XAmzTargetCreateExclusionsPreview` | `src/AmazonInspector/Models/Enums/XAmzTargetCreateExclusionsPreview.cs` |
| `CreateExclusionsPreviewError` | `src/AmazonInspector/Errors/CreateExclusionsPreviewError.cs` |

### CreateResourceGroup

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateResourceGroup(CreateResourceGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateResourceGroupError>> CreateResourceGroupAsResult(CreateResourceGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateResourceGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateResourceGroupOperationRequest` | `src/AmazonInspector/Requests/Operations/CreateResourceGroupOperationRequest.cs` |
| `XAmzTargetCreateResourceGroup` | `src/AmazonInspector/Models/Enums/XAmzTargetCreateResourceGroup.cs` |
| `CreateResourceGroupError` | `src/AmazonInspector/Errors/CreateResourceGroupError.cs` |

### DescribeCrossAccountAccessRole

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCrossAccountAccessRole(DescribeCrossAccountAccessRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeCrossAccountAccessRoleError>> DescribeCrossAccountAccessRoleAsResult(DescribeCrossAccountAccessRoleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCrossAccountAccessRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCrossAccountAccessRoleRequest` | `src/AmazonInspector/Requests/Operations/DescribeCrossAccountAccessRoleRequest.cs` |
| `XAmzTargetDescribeCrossAccountAccessRole` | `src/AmazonInspector/Models/Enums/XAmzTargetDescribeCrossAccountAccessRole.cs` |
| `DescribeCrossAccountAccessRoleError` | `src/AmazonInspector/Errors/DescribeCrossAccountAccessRoleError.cs` |

### DescribeExclusions

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeExclusions(DescribeExclusionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeExclusionsError>> DescribeExclusionsAsResult(DescribeExclusionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeExclusionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeExclusionsOperationRequest` | `src/AmazonInspector/Requests/Operations/DescribeExclusionsOperationRequest.cs` |
| `XAmzTargetDescribeExclusions` | `src/AmazonInspector/Models/Enums/XAmzTargetDescribeExclusions.cs` |
| `DescribeExclusionsError` | `src/AmazonInspector/Errors/DescribeExclusionsError.cs` |

### DescribeResourceGroups

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeResourceGroups(DescribeResourceGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeResourceGroupsError>> DescribeResourceGroupsAsResult(DescribeResourceGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeResourceGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeResourceGroupsOperationRequest` | `src/AmazonInspector/Requests/Operations/DescribeResourceGroupsOperationRequest.cs` |
| `XAmzTargetDescribeResourceGroups` | `src/AmazonInspector/Models/Enums/XAmzTargetDescribeResourceGroups.cs` |
| `DescribeResourceGroupsError` | `src/AmazonInspector/Errors/DescribeResourceGroupsError.cs` |

### DescribeRulesPackages

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRulesPackages(DescribeRulesPackagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeRulesPackagesError>> DescribeRulesPackagesAsResult(DescribeRulesPackagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRulesPackagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRulesPackagesOperationRequest` | `src/AmazonInspector/Requests/Operations/DescribeRulesPackagesOperationRequest.cs` |
| `XAmzTargetDescribeRulesPackages` | `src/AmazonInspector/Models/Enums/XAmzTargetDescribeRulesPackages.cs` |
| `DescribeRulesPackagesError` | `src/AmazonInspector/Errors/DescribeRulesPackagesError.cs` |

### GetAssessmentReport

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAssessmentReport(GetAssessmentReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAssessmentReportError>> GetAssessmentReportAsResult(GetAssessmentReportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAssessmentReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssessmentReportOperationRequest` | `src/AmazonInspector/Requests/Operations/GetAssessmentReportOperationRequest.cs` |
| `XAmzTargetGetAssessmentReport` | `src/AmazonInspector/Models/Enums/XAmzTargetGetAssessmentReport.cs` |
| `GetAssessmentReportError` | `src/AmazonInspector/Errors/GetAssessmentReportError.cs` |

### GetClustersForImage

- **Auth**: `options.Sigv4`
- **Signature**: `GetClustersForImage(GetClustersForImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetClustersForImageResponse`
- **Result**: `Task<ApiResult<GetClustersForImageResponse, GetClustersForImageError>> GetClustersForImageAsResult(GetClustersForImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetClustersForImageError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClustersForImageRequest` | `src/AmazonInspector/Requests/Operations/GetClustersForImageRequest.cs` |
| `ClusterGetRequest` | `src/AmazonInspector/Models/ClusterGetRequest.cs` |
| `GetClustersForImageResponse` | `src/AmazonInspector/Models/GetClustersForImageResponse.cs` |
| `GetClustersForImageError` | `src/AmazonInspector/Errors/GetClustersForImageError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetExclusionsPreview

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetExclusionsPreview(GetExclusionsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetExclusionsPreviewError>> GetExclusionsPreviewAsResult(GetExclusionsPreviewOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetExclusionsPreviewError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetExclusionsPreviewOperationRequest` | `src/AmazonInspector/Requests/Operations/GetExclusionsPreviewOperationRequest.cs` |
| `XAmzTargetGetExclusionsPreview` | `src/AmazonInspector/Models/Enums/XAmzTargetGetExclusionsPreview.cs` |
| `GetExclusionsPreviewError` | `src/AmazonInspector/Errors/GetExclusionsPreviewError.cs` |

### GetTelemetryMetadata

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetTelemetryMetadata(GetTelemetryMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetTelemetryMetadataError>> GetTelemetryMetadataAsResult(GetTelemetryMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTelemetryMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTelemetryMetadataOperationRequest` | `src/AmazonInspector/Requests/Operations/GetTelemetryMetadataOperationRequest.cs` |
| `XAmzTargetGetTelemetryMetadata` | `src/AmazonInspector/Models/Enums/XAmzTargetGetTelemetryMetadata.cs` |
| `GetTelemetryMetadataError` | `src/AmazonInspector/Errors/GetTelemetryMetadataError.cs` |

### ListAssessmentRunAgents

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAssessmentRunAgents(ListAssessmentRunAgentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAssessmentRunAgentsError>> ListAssessmentRunAgentsAsResult(ListAssessmentRunAgentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssessmentRunAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssessmentRunAgentsOperationRequest` | `src/AmazonInspector/Requests/Operations/ListAssessmentRunAgentsOperationRequest.cs` |
| `XAmzTargetListAssessmentRunAgents` | `src/AmazonInspector/Models/Enums/XAmzTargetListAssessmentRunAgents.cs` |
| `ListAssessmentRunAgentsError` | `src/AmazonInspector/Errors/ListAssessmentRunAgentsError.cs` |

### ListConnectorScanConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectorScanConfigurations(ListConnectorScanConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListConnectorScanConfigurationsResponse`
- **Result**: `Task<ApiResult<ListConnectorScanConfigurationsResponse, ListConnectorScanConfigurationsError>> ListConnectorScanConfigurationsAsResult(ListConnectorScanConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectorScanConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectorScanConfigurationsRequest` | `src/AmazonInspector/Requests/Operations/ListConnectorScanConfigurationsRequest.cs` |
| `ConnectorscanconfigurationsListRequest` | `src/AmazonInspector/Models/ConnectorscanconfigurationsListRequest.cs` |
| `ListConnectorScanConfigurationsResponse` | `src/AmazonInspector/Models/ListConnectorScanConfigurationsResponse.cs` |
| `ListConnectorScanConfigurationsError` | `src/AmazonInspector/Errors/ListConnectorScanConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListEventSubscriptions

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListEventSubscriptions(ListEventSubscriptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListEventSubscriptionsError>> ListEventSubscriptionsAsResult(ListEventSubscriptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEventSubscriptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventSubscriptionsOperationRequest` | `src/AmazonInspector/Requests/Operations/ListEventSubscriptionsOperationRequest.cs` |
| `XAmzTargetListEventSubscriptions` | `src/AmazonInspector/Models/Enums/XAmzTargetListEventSubscriptions.cs` |
| `ListEventSubscriptionsError` | `src/AmazonInspector/Errors/ListEventSubscriptionsError.cs` |

### ListExclusions

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListExclusions(ListExclusionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListExclusionsError>> ListExclusionsAsResult(ListExclusionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListExclusionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListExclusionsOperationRequest` | `src/AmazonInspector/Requests/Operations/ListExclusionsOperationRequest.cs` |
| `XAmzTargetListExclusions` | `src/AmazonInspector/Models/Enums/XAmzTargetListExclusions.cs` |
| `ListExclusionsError` | `src/AmazonInspector/Errors/ListExclusionsError.cs` |

### ListRulesPackages

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRulesPackages(ListRulesPackagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListRulesPackagesError>> ListRulesPackagesAsResult(ListRulesPackagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRulesPackagesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRulesPackagesOperationRequest` | `src/AmazonInspector/Requests/Operations/ListRulesPackagesOperationRequest.cs` |
| `XAmzTargetListRulesPackages` | `src/AmazonInspector/Models/Enums/XAmzTargetListRulesPackages.cs` |
| `ListRulesPackagesError` | `src/AmazonInspector/Errors/ListRulesPackagesError.cs` |

### PreviewAgents

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PreviewAgents(PreviewAgentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PreviewAgentsError>> PreviewAgentsAsResult(PreviewAgentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PreviewAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreviewAgentsOperationRequest` | `src/AmazonInspector/Requests/Operations/PreviewAgentsOperationRequest.cs` |
| `XAmzTargetInspector2OperationsApi` | `src/AmazonInspector/Models/Enums/XAmzTargetInspector2OperationsApi.cs` |
| `PreviewAgentsError` | `src/AmazonInspector/Errors/PreviewAgentsError.cs` |

### RegisterCrossAccountAccessRole

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RegisterCrossAccountAccessRole(RegisterCrossAccountAccessRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RegisterCrossAccountAccessRoleError>> RegisterCrossAccountAccessRoleAsResult(RegisterCrossAccountAccessRoleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterCrossAccountAccessRoleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterCrossAccountAccessRoleOperationRequest` | `src/AmazonInspector/Requests/Operations/RegisterCrossAccountAccessRoleOperationRequest.cs` |
| `XAmzTargetRegisterCrossAccountAccessRole` | `src/AmazonInspector/Models/Enums/XAmzTargetRegisterCrossAccountAccessRole.cs` |
| `RegisterCrossAccountAccessRoleError` | `src/AmazonInspector/Errors/RegisterCrossAccountAccessRoleError.cs` |

### RemoveAttributesFromFindings

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveAttributesFromFindings(RemoveAttributesFromFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveAttributesFromFindingsError>> RemoveAttributesFromFindingsAsResult(RemoveAttributesFromFindingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveAttributesFromFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveAttributesFromFindingsOperationRequest` | `src/AmazonInspector/Requests/Operations/RemoveAttributesFromFindingsOperationRequest.cs` |
| `XAmzTargetRemoveAttributesFromFindings` | `src/AmazonInspector/Models/Enums/XAmzTargetRemoveAttributesFromFindings.cs` |
| `RemoveAttributesFromFindingsError` | `src/AmazonInspector/Errors/RemoveAttributesFromFindingsError.cs` |

### ScanSbom

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ScanSbom(ScanSbomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ScanSbomResponse`
- **Result**: `Task<ApiResult<ScanSbomResponse, ScanSbomError>> ScanSbomAsResult(ScanSbomOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ScanSbomError>` — **Case A (typed)**
- **Error accessors**: `TryGetInspectorScanValidationException([NotNullWhen(true)] out InspectorScanValidationException? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInspectorScanInternalServerException([NotNullWhen(true)] out InspectorScanInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScanSbomOperationRequest` | `src/AmazonInspector/Requests/Operations/ScanSbomOperationRequest.cs` |
| `ScanSbomRequest` | `src/AmazonInspector/Models/ScanSbomRequest.cs` |
| `ScanSbomResponse` | `src/AmazonInspector/Models/ScanSbomResponse.cs` |
| `ScanSbomError` | `src/AmazonInspector/Errors/ScanSbomError.cs` |
| `InspectorScanValidationException` | `src/AmazonInspector/Models/InspectorScanValidationException.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InspectorScanInternalServerException` | `src/AmazonInspector/Models/InspectorScanInternalServerException.cs` |

### SubscribeToEvent

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SubscribeToEvent(SubscribeToEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SubscribeToEventError>> SubscribeToEventAsResult(SubscribeToEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SubscribeToEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubscribeToEventOperationRequest` | `src/AmazonInspector/Requests/Operations/SubscribeToEventOperationRequest.cs` |
| `XAmzTargetSubscribeToEvent` | `src/AmazonInspector/Models/Enums/XAmzTargetSubscribeToEvent.cs` |
| `SubscribeToEventError` | `src/AmazonInspector/Errors/SubscribeToEventError.cs` |

### UnsubscribeFromEvent

- **Server group**: `DefaultInspector2AssessmentRunApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UnsubscribeFromEvent(UnsubscribeFromEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UnsubscribeFromEventError>> UnsubscribeFromEventAsResult(UnsubscribeFromEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnsubscribeFromEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnsubscribeFromEventOperationRequest` | `src/AmazonInspector/Requests/Operations/UnsubscribeFromEventOperationRequest.cs` |
| `XAmzTargetUnsubscribeFromEvent` | `src/AmazonInspector/Models/Enums/XAmzTargetUnsubscribeFromEvent.cs` |
| `UnsubscribeFromEventError` | `src/AmazonInspector/Errors/UnsubscribeFromEventError.cs` |

### UpdateConnectorScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnectorScanConfiguration(UpdateConnectorScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateConnectorScanConfigurationError>> UpdateConnectorScanConfigurationAsResult(UpdateConnectorScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectorScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectorScanConfigurationRequest` | `src/AmazonInspector/Requests/Operations/UpdateConnectorScanConfigurationRequest.cs` |
| `ConnectorscanconfigurationUpdateRequest` | `src/AmazonInspector/Models/ConnectorscanconfigurationUpdateRequest.cs` |
| `UpdateConnectorScanConfigurationError` | `src/AmazonInspector/Errors/UpdateConnectorScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

