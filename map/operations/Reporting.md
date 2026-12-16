<!-- Generated file — do not edit; regenerated with the SDK. -->

# Reporting — operations

Accessor: `client.Reporting` · Source: `src/AmazonInspector/Api/Reporting.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelFindingsReport

- **Auth**: `options.Sigv4`
- **Signature**: `CancelFindingsReport(CancelFindingsReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CancelFindingsReportResponse`
- **Result**: `Task<ApiResult<CancelFindingsReportResponse, CancelFindingsReportError>> CancelFindingsReportAsResult(CancelFindingsReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelFindingsReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelFindingsReportRequest` | `src/AmazonInspector/Requests/Reporting/CancelFindingsReportRequest.cs` |
| `ReportingCancelRequest` | `src/AmazonInspector/Models/ReportingCancelRequest.cs` |
| `CancelFindingsReportResponse` | `src/AmazonInspector/Models/CancelFindingsReportResponse.cs` |
| `CancelFindingsReportError` | `src/AmazonInspector/Errors/CancelFindingsReportError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### CreateFindingsReport

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFindingsReport(CreateFindingsReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateFindingsReportResponse`
- **Result**: `Task<ApiResult<CreateFindingsReportResponse, CreateFindingsReportError>> CreateFindingsReportAsResult(CreateFindingsReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFindingsReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFindingsReportRequest` | `src/AmazonInspector/Requests/Reporting/CreateFindingsReportRequest.cs` |
| `ReportingCreateRequest` | `src/AmazonInspector/Models/ReportingCreateRequest.cs` |
| `CreateFindingsReportResponse` | `src/AmazonInspector/Models/CreateFindingsReportResponse.cs` |
| `CreateFindingsReportError` | `src/AmazonInspector/Errors/CreateFindingsReportError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetFindingsReportStatus2

- **Auth**: `options.Sigv4`
- **Signature**: `GetFindingsReportStatus2(GetFindingsReportStatus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetFindingsReportStatusResponse`
- **Result**: `Task<ApiResult<GetFindingsReportStatusResponse, GetFindingsReportStatus2Error>> GetFindingsReportStatus2AsResult(GetFindingsReportStatus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetFindingsReportStatus2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetFindingsReportStatus2Request` | `src/AmazonInspector/Requests/Reporting/GetFindingsReportStatus2Request.cs` |
| `ReportingStatusGetRequest` | `src/AmazonInspector/Models/ReportingStatusGetRequest.cs` |
| `GetFindingsReportStatusResponse` | `src/AmazonInspector/Models/GetFindingsReportStatusResponse.cs` |
| `GetFindingsReportStatus2Error` | `src/AmazonInspector/Errors/GetFindingsReportStatus2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

