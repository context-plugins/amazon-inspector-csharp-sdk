<!-- Generated file — do not edit; regenerated with the SDK. -->

# Cis — operations

Accessor: `client.Cis` · Source: `src/AmazonInspector/Api/Cis.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCisScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCisScanConfiguration(CreateCisScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCisScanConfigurationResponse`
- **Result**: `Task<ApiResult<CreateCisScanConfigurationResponse, CreateCisScanConfigurationError>> CreateCisScanConfigurationAsResult(CreateCisScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCisScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCisScanConfigurationRequest` | `src/AmazonInspector/Requests/Cis/CreateCisScanConfigurationRequest.cs` |
| `CisScanConfigurationCreateRequest` | `src/AmazonInspector/Models/CisScanConfigurationCreateRequest.cs` |
| `CreateCisScanConfigurationResponse` | `src/AmazonInspector/Models/CreateCisScanConfigurationResponse.cs` |
| `CreateCisScanConfigurationError` | `src/AmazonInspector/Errors/CreateCisScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### DeleteCisScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCisScanConfiguration(DeleteCisScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteCisScanConfigurationResponse`
- **Result**: `Task<ApiResult<DeleteCisScanConfigurationResponse, DeleteCisScanConfigurationError>> DeleteCisScanConfigurationAsResult(DeleteCisScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCisScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCisScanConfigurationRequest` | `src/AmazonInspector/Requests/Cis/DeleteCisScanConfigurationRequest.cs` |
| `DeleteCisScanConfigurationResponse` | `src/AmazonInspector/Models/DeleteCisScanConfigurationResponse.cs` |
| `DeleteCisScanConfigurationError` | `src/AmazonInspector/Errors/DeleteCisScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetCisScanReport

- **Auth**: `options.Sigv4`
- **Signature**: `GetCisScanReport(GetCisScanReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetCisScanReportResponse`
- **Result**: `Task<ApiResult<GetCisScanReportResponse, GetCisScanReportError>> GetCisScanReportAsResult(GetCisScanReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCisScanReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCisScanReportRequest` | `src/AmazonInspector/Requests/Cis/GetCisScanReportRequest.cs` |
| `CisScanReportGetRequest` | `src/AmazonInspector/Models/CisScanReportGetRequest.cs` |
| `GetCisScanReportResponse` | `src/AmazonInspector/Models/GetCisScanReportResponse.cs` |
| `GetCisScanReportError` | `src/AmazonInspector/Errors/GetCisScanReportError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetCisScanResultDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetCisScanResultDetails(GetCisScanResultDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetCisScanResultDetailsResponse`
- **Result**: `Task<ApiResult<GetCisScanResultDetailsResponse, GetCisScanResultDetailsError>> GetCisScanResultDetailsAsResult(GetCisScanResultDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCisScanResultDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCisScanResultDetailsRequest` | `src/AmazonInspector/Requests/Cis/GetCisScanResultDetailsRequest.cs` |
| `CisScanResultDetailsGetRequest` | `src/AmazonInspector/Models/CisScanResultDetailsGetRequest.cs` |
| `GetCisScanResultDetailsResponse` | `src/AmazonInspector/Models/GetCisScanResultDetailsResponse.cs` |
| `GetCisScanResultDetailsError` | `src/AmazonInspector/Errors/GetCisScanResultDetailsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListCisScanConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCisScanConfigurations(ListCisScanConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCisScanConfigurationsResponse`
- **Result**: `Task<ApiResult<ListCisScanConfigurationsResponse, ListCisScanConfigurationsError>> ListCisScanConfigurationsAsResult(ListCisScanConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCisScanConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCisScanConfigurationsRequest` | `src/AmazonInspector/Requests/Cis/ListCisScanConfigurationsRequest.cs` |
| `CisScanConfigurationListRequest` | `src/AmazonInspector/Models/CisScanConfigurationListRequest.cs` |
| `ListCisScanConfigurationsResponse` | `src/AmazonInspector/Models/ListCisScanConfigurationsResponse.cs` |
| `ListCisScanConfigurationsError` | `src/AmazonInspector/Errors/ListCisScanConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListCisScanResultsAggregatedByChecks

- **Auth**: `options.Sigv4`
- **Signature**: `ListCisScanResultsAggregatedByChecks(ListCisScanResultsAggregatedByChecksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCisScanResultsAggregatedByChecksResponse`
- **Result**: `Task<ApiResult<ListCisScanResultsAggregatedByChecksResponse, ListCisScanResultsAggregatedByChecksError>> ListCisScanResultsAggregatedByChecksAsResult(ListCisScanResultsAggregatedByChecksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCisScanResultsAggregatedByChecksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCisScanResultsAggregatedByChecksRequest` | `src/AmazonInspector/Requests/Cis/ListCisScanResultsAggregatedByChecksRequest.cs` |
| `CisScanResultCheckListRequest` | `src/AmazonInspector/Models/CisScanResultCheckListRequest.cs` |
| `ListCisScanResultsAggregatedByChecksResponse` | `src/AmazonInspector/Models/ListCisScanResultsAggregatedByChecksResponse.cs` |
| `ListCisScanResultsAggregatedByChecksError` | `src/AmazonInspector/Errors/ListCisScanResultsAggregatedByChecksError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListCisScanResultsAggregatedByTargetResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListCisScanResultsAggregatedByTargetResource(ListCisScanResultsAggregatedByTargetResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCisScanResultsAggregatedByTargetResourceResponse`
- **Result**: `Task<ApiResult<ListCisScanResultsAggregatedByTargetResourceResponse, ListCisScanResultsAggregatedByTargetResourceError>> ListCisScanResultsAggregatedByTargetResourceAsResult(ListCisScanResultsAggregatedByTargetResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCisScanResultsAggregatedByTargetResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCisScanResultsAggregatedByTargetResourceRequest` | `src/AmazonInspector/Requests/Cis/ListCisScanResultsAggregatedByTargetResourceRequest.cs` |
| `CisScanResultResourceListRequest` | `src/AmazonInspector/Models/CisScanResultResourceListRequest.cs` |
| `ListCisScanResultsAggregatedByTargetResourceResponse` | `src/AmazonInspector/Models/ListCisScanResultsAggregatedByTargetResourceResponse.cs` |
| `ListCisScanResultsAggregatedByTargetResourceError` | `src/AmazonInspector/Errors/ListCisScanResultsAggregatedByTargetResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListCisScans

- **Auth**: `options.Sigv4`
- **Signature**: `ListCisScans(ListCisScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListCisScansResponse`
- **Result**: `Task<ApiResult<ListCisScansResponse, ListCisScansError>> ListCisScansAsResult(ListCisScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCisScansError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCisScansRequest` | `src/AmazonInspector/Requests/Cis/ListCisScansRequest.cs` |
| `CisScanListRequest` | `src/AmazonInspector/Models/CisScanListRequest.cs` |
| `ListCisScansResponse` | `src/AmazonInspector/Models/ListCisScansResponse.cs` |
| `ListCisScansError` | `src/AmazonInspector/Errors/ListCisScansError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### UpdateCisScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCisScanConfiguration(UpdateCisScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateCisScanConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateCisScanConfigurationResponse, UpdateCisScanConfigurationError>> UpdateCisScanConfigurationAsResult(UpdateCisScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCisScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCisScanConfigurationRequest` | `src/AmazonInspector/Requests/Cis/UpdateCisScanConfigurationRequest.cs` |
| `CisScanConfigurationUpdateRequest` | `src/AmazonInspector/Models/CisScanConfigurationUpdateRequest.cs` |
| `UpdateCisScanConfigurationResponse` | `src/AmazonInspector/Models/UpdateCisScanConfigurationResponse.cs` |
| `UpdateCisScanConfigurationError` | `src/AmazonInspector/Errors/UpdateCisScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

