<!-- Generated file — do not edit; regenerated with the SDK. -->

# Accountpermissions — operations

Accessor: `client.Accountpermissions` · Source: `src/AmazonInspector/Api/Accountpermissions.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListAccountPermissions

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountPermissions(ListAccountPermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAccountPermissionsResponse`
- **Result**: `Task<ApiResult<ListAccountPermissionsResponse, ListAccountPermissionsError>> ListAccountPermissionsAsResult(ListAccountPermissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccountPermissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountPermissionsRequest` | `src/AmazonInspector/Requests/Accountpermissions/ListAccountPermissionsRequest.cs` |
| `AccountpermissionsListRequest` | `src/AmazonInspector/Models/AccountpermissionsListRequest.cs` |
| `ListAccountPermissionsResponse` | `src/AmazonInspector/Models/ListAccountPermissionsResponse.cs` |
| `ListAccountPermissionsError` | `src/AmazonInspector/Errors/ListAccountPermissionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

