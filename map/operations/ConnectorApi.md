<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConnectorApi — operations

Accessor: `client.ConnectorApi` · Source: `src/AmazonInspector/Api/ConnectorApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConnector

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnector(CreateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateConnectorResponse`
- **Result**: `Task<ApiResult<CreateConnectorResponse, CreateConnectorError>> CreateConnectorAsResult(CreateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectorRequest` | `src/AmazonInspector/Requests/ConnectorApi/CreateConnectorRequest.cs` |
| `ConnectorCreateRequest` | `src/AmazonInspector/Models/ConnectorCreateRequest.cs` |
| `CreateConnectorResponse` | `src/AmazonInspector/Models/CreateConnectorResponse.cs` |
| `CreateConnectorError` | `src/AmazonInspector/Errors/CreateConnectorError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInspector/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### DeleteConnector

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnector(DeleteConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteConnectorError>> DeleteConnectorAsResult(DeleteConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectorRequest` | `src/AmazonInspector/Requests/ConnectorApi/DeleteConnectorRequest.cs` |
| `ConnectorDeleteRequest` | `src/AmazonInspector/Models/ConnectorDeleteRequest.cs` |
| `DeleteConnectorError` | `src/AmazonInspector/Errors/DeleteConnectorError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListConnectors

- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectors(ListConnectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListConnectorsResponse`
- **Result**: `Task<ApiResult<ListConnectorsResponse, ListConnectorsError>> ListConnectorsAsResult(ListConnectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectorsRequest` | `src/AmazonInspector/Requests/ConnectorApi/ListConnectorsRequest.cs` |
| `ConnectorListRequest` | `src/AmazonInspector/Models/ConnectorListRequest.cs` |
| `ListConnectorsResponse` | `src/AmazonInspector/Models/ListConnectorsResponse.cs` |
| `ListConnectorsError` | `src/AmazonInspector/Errors/ListConnectorsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### UpdateConnector

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnector(UpdateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateConnectorResponse`
- **Result**: `Task<ApiResult<UpdateConnectorResponse, UpdateConnectorError>> UpdateConnectorAsResult(UpdateConnectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectorRequest` | `src/AmazonInspector/Requests/ConnectorApi/UpdateConnectorRequest.cs` |
| `ConnectorUpdateRequest` | `src/AmazonInspector/Models/ConnectorUpdateRequest.cs` |
| `UpdateConnectorResponse` | `src/AmazonInspector/Models/UpdateConnectorResponse.cs` |
| `UpdateConnectorError` | `src/AmazonInspector/Errors/UpdateConnectorError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

