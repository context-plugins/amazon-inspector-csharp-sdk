<!-- Generated file — do not edit; regenerated with the SDK. -->

# Codesecurity — operations

Accessor: `client.Codesecurity` · Source: `src/AmazonInspector/Api/Codesecurity.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchAssociateCodeSecurityScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `BatchAssociateCodeSecurityScanConfiguration(BatchAssociateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchAssociateCodeSecurityScanConfigurationResponse`
- **Result**: `Task<ApiResult<BatchAssociateCodeSecurityScanConfigurationResponse, BatchAssociateCodeSecurityScanConfigurationError>> BatchAssociateCodeSecurityScanConfigurationAsResult(BatchAssociateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAssociateCodeSecurityScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAssociateCodeSecurityScanConfigurationRequest` | `src/AmazonInspector/Requests/Codesecurity/BatchAssociateCodeSecurityScanConfigurationRequest.cs` |
| `CodesecurityScanConfigurationBatchAssociateRequest` | `src/AmazonInspector/Models/CodesecurityScanConfigurationBatchAssociateRequest.cs` |
| `BatchAssociateCodeSecurityScanConfigurationResponse` | `src/AmazonInspector/Models/BatchAssociateCodeSecurityScanConfigurationResponse.cs` |
| `BatchAssociateCodeSecurityScanConfigurationError` | `src/AmazonInspector/Errors/BatchAssociateCodeSecurityScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### BatchDisassociateCodeSecurityScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDisassociateCodeSecurityScanConfiguration(BatchDisassociateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchDisassociateCodeSecurityScanConfigurationResponse`
- **Result**: `Task<ApiResult<BatchDisassociateCodeSecurityScanConfigurationResponse, BatchDisassociateCodeSecurityScanConfigurationError>> BatchDisassociateCodeSecurityScanConfigurationAsResult(BatchDisassociateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDisassociateCodeSecurityScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDisassociateCodeSecurityScanConfigurationRequest` | `src/AmazonInspector/Requests/Codesecurity/BatchDisassociateCodeSecurityScanConfigurationRequest.cs` |
| `CodesecurityScanConfigurationBatchDisassociateRequest` | `src/AmazonInspector/Models/CodesecurityScanConfigurationBatchDisassociateRequest.cs` |
| `BatchDisassociateCodeSecurityScanConfigurationResponse` | `src/AmazonInspector/Models/BatchDisassociateCodeSecurityScanConfigurationResponse.cs` |
| `BatchDisassociateCodeSecurityScanConfigurationError` | `src/AmazonInspector/Errors/BatchDisassociateCodeSecurityScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### CreateCodeSecurityIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCodeSecurityIntegration(CreateCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCodeSecurityIntegrationResponse`
- **Result**: `Task<ApiResult<CreateCodeSecurityIntegrationResponse, CreateCodeSecurityIntegrationError>> CreateCodeSecurityIntegrationAsResult(CreateCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCodeSecurityIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCodeSecurityIntegrationRequest` | `src/AmazonInspector/Requests/Codesecurity/CreateCodeSecurityIntegrationRequest.cs` |
| `CodesecurityIntegrationCreateRequest` | `src/AmazonInspector/Models/CodesecurityIntegrationCreateRequest.cs` |
| `CreateCodeSecurityIntegrationResponse` | `src/AmazonInspector/Models/CreateCodeSecurityIntegrationResponse.cs` |
| `CreateCodeSecurityIntegrationError` | `src/AmazonInspector/Errors/CreateCodeSecurityIntegrationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInspector/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### CreateCodeSecurityScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCodeSecurityScanConfiguration(CreateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCodeSecurityScanConfigurationResponse`
- **Result**: `Task<ApiResult<CreateCodeSecurityScanConfigurationResponse, CreateCodeSecurityScanConfigurationError>> CreateCodeSecurityScanConfigurationAsResult(CreateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCodeSecurityScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCodeSecurityScanConfigurationRequest` | `src/AmazonInspector/Requests/Codesecurity/CreateCodeSecurityScanConfigurationRequest.cs` |
| `CodesecurityScanConfigurationCreateRequest` | `src/AmazonInspector/Models/CodesecurityScanConfigurationCreateRequest.cs` |
| `CreateCodeSecurityScanConfigurationResponse` | `src/AmazonInspector/Models/CreateCodeSecurityScanConfigurationResponse.cs` |
| `CreateCodeSecurityScanConfigurationError` | `src/AmazonInspector/Errors/CreateCodeSecurityScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInspector/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### DeleteCodeSecurityIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCodeSecurityIntegration(DeleteCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteCodeSecurityIntegrationResponse`
- **Result**: `Task<ApiResult<DeleteCodeSecurityIntegrationResponse, DeleteCodeSecurityIntegrationError>> DeleteCodeSecurityIntegrationAsResult(DeleteCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCodeSecurityIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCodeSecurityIntegrationRequest` | `src/AmazonInspector/Requests/Codesecurity/DeleteCodeSecurityIntegrationRequest.cs` |
| `CodesecurityIntegrationDeleteRequest` | `src/AmazonInspector/Models/CodesecurityIntegrationDeleteRequest.cs` |
| `DeleteCodeSecurityIntegrationResponse` | `src/AmazonInspector/Models/DeleteCodeSecurityIntegrationResponse.cs` |
| `DeleteCodeSecurityIntegrationError` | `src/AmazonInspector/Errors/DeleteCodeSecurityIntegrationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### DeleteCodeSecurityScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCodeSecurityScanConfiguration(DeleteCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteCodeSecurityScanConfigurationResponse`
- **Result**: `Task<ApiResult<DeleteCodeSecurityScanConfigurationResponse, DeleteCodeSecurityScanConfigurationError>> DeleteCodeSecurityScanConfigurationAsResult(DeleteCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCodeSecurityScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCodeSecurityScanConfigurationRequest` | `src/AmazonInspector/Requests/Codesecurity/DeleteCodeSecurityScanConfigurationRequest.cs` |
| `CodesecurityScanConfigurationDeleteRequest` | `src/AmazonInspector/Models/CodesecurityScanConfigurationDeleteRequest.cs` |
| `DeleteCodeSecurityScanConfigurationResponse` | `src/AmazonInspector/Models/DeleteCodeSecurityScanConfigurationResponse.cs` |
| `DeleteCodeSecurityScanConfigurationError` | `src/AmazonInspector/Errors/DeleteCodeSecurityScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetCodeSecurityIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `GetCodeSecurityIntegration(GetCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetCodeSecurityIntegrationResponse`
- **Result**: `Task<ApiResult<GetCodeSecurityIntegrationResponse, GetCodeSecurityIntegrationError>> GetCodeSecurityIntegrationAsResult(GetCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCodeSecurityIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCodeSecurityIntegrationRequest` | `src/AmazonInspector/Requests/Codesecurity/GetCodeSecurityIntegrationRequest.cs` |
| `CodesecurityIntegrationGetRequest` | `src/AmazonInspector/Models/CodesecurityIntegrationGetRequest.cs` |
| `GetCodeSecurityIntegrationResponse` | `src/AmazonInspector/Models/GetCodeSecurityIntegrationResponse.cs` |
| `GetCodeSecurityIntegrationError` | `src/AmazonInspector/Errors/GetCodeSecurityIntegrationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetCodeSecurityScan

- **Auth**: `options.Sigv4`
- **Signature**: `GetCodeSecurityScan(GetCodeSecurityScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetCodeSecurityScanResponse`
- **Result**: `Task<ApiResult<GetCodeSecurityScanResponse, GetCodeSecurityScanError>> GetCodeSecurityScanAsResult(GetCodeSecurityScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCodeSecurityScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCodeSecurityScanRequest` | `src/AmazonInspector/Requests/Codesecurity/GetCodeSecurityScanRequest.cs` |
| `CodesecurityScanGetRequest` | `src/AmazonInspector/Models/CodesecurityScanGetRequest.cs` |
| `GetCodeSecurityScanResponse` | `src/AmazonInspector/Models/GetCodeSecurityScanResponse.cs` |
| `GetCodeSecurityScanError` | `src/AmazonInspector/Errors/GetCodeSecurityScanError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetCodeSecurityScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetCodeSecurityScanConfiguration(GetCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetCodeSecurityScanConfigurationResponse`
- **Result**: `Task<ApiResult<GetCodeSecurityScanConfigurationResponse, GetCodeSecurityScanConfigurationError>> GetCodeSecurityScanConfigurationAsResult(GetCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCodeSecurityScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCodeSecurityScanConfigurationRequest` | `src/AmazonInspector/Requests/Codesecurity/GetCodeSecurityScanConfigurationRequest.cs` |
| `CodesecurityScanConfigurationGetRequest` | `src/AmazonInspector/Models/CodesecurityScanConfigurationGetRequest.cs` |
| `GetCodeSecurityScanConfigurationResponse` | `src/AmazonInspector/Models/GetCodeSecurityScanConfigurationResponse.cs` |
| `GetCodeSecurityScanConfigurationError` | `src/AmazonInspector/Errors/GetCodeSecurityScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListCodeSecurityIntegrations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCodeSecurityIntegrations(ListCodeSecurityIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCodeSecurityIntegrationsResponse`
- **Result**: `Task<ApiResult<ListCodeSecurityIntegrationsResponse, ListCodeSecurityIntegrationsError>> ListCodeSecurityIntegrationsAsResult(ListCodeSecurityIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCodeSecurityIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCodeSecurityIntegrationsRequest` | `src/AmazonInspector/Requests/Codesecurity/ListCodeSecurityIntegrationsRequest.cs` |
| `ListCodeSecurityIntegrationsResponse` | `src/AmazonInspector/Models/ListCodeSecurityIntegrationsResponse.cs` |
| `ListCodeSecurityIntegrationsError` | `src/AmazonInspector/Errors/ListCodeSecurityIntegrationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListCodeSecurityScanConfigurationAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCodeSecurityScanConfigurationAssociations(ListCodeSecurityScanConfigurationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCodeSecurityScanConfigurationAssociationsResponse`
- **Result**: `Task<ApiResult<ListCodeSecurityScanConfigurationAssociationsResponse, ListCodeSecurityScanConfigurationAssociationsError>> ListCodeSecurityScanConfigurationAssociationsAsResult(ListCodeSecurityScanConfigurationAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCodeSecurityScanConfigurationAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCodeSecurityScanConfigurationAssociationsRequest` | `src/AmazonInspector/Requests/Codesecurity/ListCodeSecurityScanConfigurationAssociationsRequest.cs` |
| `CodesecurityScanConfigurationAssociationsListRequest` | `src/AmazonInspector/Models/CodesecurityScanConfigurationAssociationsListRequest.cs` |
| `ListCodeSecurityScanConfigurationAssociationsResponse` | `src/AmazonInspector/Models/ListCodeSecurityScanConfigurationAssociationsResponse.cs` |
| `ListCodeSecurityScanConfigurationAssociationsError` | `src/AmazonInspector/Errors/ListCodeSecurityScanConfigurationAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListCodeSecurityScanConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCodeSecurityScanConfigurations(ListCodeSecurityScanConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCodeSecurityScanConfigurationsResponse`
- **Result**: `Task<ApiResult<ListCodeSecurityScanConfigurationsResponse, ListCodeSecurityScanConfigurationsError>> ListCodeSecurityScanConfigurationsAsResult(ListCodeSecurityScanConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListCodeSecurityScanConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCodeSecurityScanConfigurationsRequest` | `src/AmazonInspector/Requests/Codesecurity/ListCodeSecurityScanConfigurationsRequest.cs` |
| `ListCodeSecurityScanConfigurationsResponse` | `src/AmazonInspector/Models/ListCodeSecurityScanConfigurationsResponse.cs` |
| `ListCodeSecurityScanConfigurationsError` | `src/AmazonInspector/Errors/ListCodeSecurityScanConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### StartCodeSecurityScan

- **Auth**: `options.Sigv4`
- **Signature**: `StartCodeSecurityScan(StartCodeSecurityScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartCodeSecurityScanResponse`
- **Result**: `Task<ApiResult<StartCodeSecurityScanResponse, StartCodeSecurityScanError>> StartCodeSecurityScanAsResult(StartCodeSecurityScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartCodeSecurityScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartCodeSecurityScanRequest` | `src/AmazonInspector/Requests/Codesecurity/StartCodeSecurityScanRequest.cs` |
| `CodesecurityScanStartRequest` | `src/AmazonInspector/Models/CodesecurityScanStartRequest.cs` |
| `StartCodeSecurityScanResponse` | `src/AmazonInspector/Models/StartCodeSecurityScanResponse.cs` |
| `StartCodeSecurityScanError` | `src/AmazonInspector/Errors/StartCodeSecurityScanError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### UpdateCodeSecurityIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCodeSecurityIntegration(UpdateCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateCodeSecurityIntegrationResponse`
- **Result**: `Task<ApiResult<UpdateCodeSecurityIntegrationResponse, UpdateCodeSecurityIntegrationError>> UpdateCodeSecurityIntegrationAsResult(UpdateCodeSecurityIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCodeSecurityIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCodeSecurityIntegrationRequest` | `src/AmazonInspector/Requests/Codesecurity/UpdateCodeSecurityIntegrationRequest.cs` |
| `CodesecurityIntegrationUpdateRequest` | `src/AmazonInspector/Models/CodesecurityIntegrationUpdateRequest.cs` |
| `UpdateCodeSecurityIntegrationResponse` | `src/AmazonInspector/Models/UpdateCodeSecurityIntegrationResponse.cs` |
| `UpdateCodeSecurityIntegrationError` | `src/AmazonInspector/Errors/UpdateCodeSecurityIntegrationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### UpdateCodeSecurityScanConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCodeSecurityScanConfiguration(UpdateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateCodeSecurityScanConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateCodeSecurityScanConfigurationResponse, UpdateCodeSecurityScanConfigurationError>> UpdateCodeSecurityScanConfigurationAsResult(UpdateCodeSecurityScanConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCodeSecurityScanConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCodeSecurityScanConfigurationRequest` | `src/AmazonInspector/Requests/Codesecurity/UpdateCodeSecurityScanConfigurationRequest.cs` |
| `CodesecurityScanConfigurationUpdateRequest` | `src/AmazonInspector/Models/CodesecurityScanConfigurationUpdateRequest.cs` |
| `UpdateCodeSecurityScanConfigurationResponse` | `src/AmazonInspector/Models/UpdateCodeSecurityScanConfigurationResponse.cs` |
| `UpdateCodeSecurityScanConfigurationError` | `src/AmazonInspector/Errors/UpdateCodeSecurityScanConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

