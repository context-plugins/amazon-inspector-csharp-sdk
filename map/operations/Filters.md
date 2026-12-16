<!-- Generated file — do not edit; regenerated with the SDK. -->

# Filters — operations

Accessor: `client.Filters` · Source: `src/AmazonInspector/Api/Filters.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFilter

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFilter(CreateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateFilterResponse`
- **Result**: `Task<ApiResult<CreateFilterResponse, CreateFilterError>> CreateFilterAsResult(CreateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFilterRequest` | `src/AmazonInspector/Requests/Filters/CreateFilterRequest.cs` |
| `FiltersCreateRequest` | `src/AmazonInspector/Models/FiltersCreateRequest.cs` |
| `CreateFilterResponse` | `src/AmazonInspector/Models/CreateFilterResponse.cs` |
| `CreateFilterError` | `src/AmazonInspector/Errors/CreateFilterError.cs` |
| `BadRequestException` | `src/AmazonInspector/Models/BadRequestException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInspector/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### DeleteFilter

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFilter(DeleteFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteFilterResponse`
- **Result**: `Task<ApiResult<DeleteFilterResponse, DeleteFilterError>> DeleteFilterAsResult(DeleteFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFilterRequest` | `src/AmazonInspector/Requests/Filters/DeleteFilterRequest.cs` |
| `FiltersDeleteRequest` | `src/AmazonInspector/Models/FiltersDeleteRequest.cs` |
| `DeleteFilterResponse` | `src/AmazonInspector/Models/DeleteFilterResponse.cs` |
| `DeleteFilterError` | `src/AmazonInspector/Errors/DeleteFilterError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListFilters

- **Auth**: `options.Sigv4`
- **Signature**: `ListFilters(ListFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListFiltersResponse`
- **Result**: `Task<ApiResult<ListFiltersResponse, ListFiltersError>> ListFiltersAsResult(ListFiltersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFiltersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFiltersRequest` | `src/AmazonInspector/Requests/Filters/ListFiltersRequest.cs` |
| `FiltersListRequest` | `src/AmazonInspector/Models/FiltersListRequest.cs` |
| `ListFiltersResponse` | `src/AmazonInspector/Models/ListFiltersResponse.cs` |
| `ListFiltersError` | `src/AmazonInspector/Errors/ListFiltersError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### UpdateFilter

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFilter(UpdateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateFilterResponse`
- **Result**: `Task<ApiResult<UpdateFilterResponse, UpdateFilterError>> UpdateFilterAsResult(UpdateFilterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFilterRequest` | `src/AmazonInspector/Requests/Filters/UpdateFilterRequest.cs` |
| `FiltersUpdateRequest` | `src/AmazonInspector/Models/FiltersUpdateRequest.cs` |
| `UpdateFilterResponse` | `src/AmazonInspector/Models/UpdateFilterResponse.cs` |
| `UpdateFilterError` | `src/AmazonInspector/Errors/UpdateFilterError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

