<!-- Generated file — do not edit; regenerated with the SDK. -->

# Sbomexport — operations

Accessor: `client.Sbomexport` · Source: `src/AmazonInspector/Api/Sbomexport.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelSbomExport

- **Auth**: `options.Sigv4`
- **Signature**: `CancelSbomExport(CancelSbomExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CancelSbomExportResponse`
- **Result**: `Task<ApiResult<CancelSbomExportResponse, CancelSbomExportError>> CancelSbomExportAsResult(CancelSbomExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelSbomExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelSbomExportRequest` | `src/AmazonInspector/Requests/Sbomexport/CancelSbomExportRequest.cs` |
| `SbomexportCancelRequest` | `src/AmazonInspector/Models/SbomexportCancelRequest.cs` |
| `CancelSbomExportResponse` | `src/AmazonInspector/Models/CancelSbomExportResponse.cs` |
| `CancelSbomExportError` | `src/AmazonInspector/Errors/CancelSbomExportError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### CreateSbomExport

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSbomExport(CreateSbomExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSbomExportResponse`
- **Result**: `Task<ApiResult<CreateSbomExportResponse, CreateSbomExportError>> CreateSbomExportAsResult(CreateSbomExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSbomExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSbomExportRequest` | `src/AmazonInspector/Requests/Sbomexport/CreateSbomExportRequest.cs` |
| `SbomexportCreateRequest` | `src/AmazonInspector/Models/SbomexportCreateRequest.cs` |
| `CreateSbomExportResponse` | `src/AmazonInspector/Models/CreateSbomExportResponse.cs` |
| `CreateSbomExportError` | `src/AmazonInspector/Errors/CreateSbomExportError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetSbomExport

- **Auth**: `options.Sigv4`
- **Signature**: `GetSbomExport(GetSbomExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetSbomExportResponse`
- **Result**: `Task<ApiResult<GetSbomExportResponse, GetSbomExportError>> GetSbomExportAsResult(GetSbomExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSbomExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSbomExportRequest` | `src/AmazonInspector/Requests/Sbomexport/GetSbomExportRequest.cs` |
| `SbomexportGetRequest` | `src/AmazonInspector/Models/SbomexportGetRequest.cs` |
| `GetSbomExportResponse` | `src/AmazonInspector/Models/GetSbomExportResponse.cs` |
| `GetSbomExportError` | `src/AmazonInspector/Errors/GetSbomExportError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

