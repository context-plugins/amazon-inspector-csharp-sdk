<!-- Generated file — do not edit; regenerated with the SDK. -->

# Delegatedadminaccounts — operations

Accessor: `client.Delegatedadminaccounts` · Source: `src/AmazonInspector/Api/Delegatedadminaccounts.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableDelegatedAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DisableDelegatedAdminAccount(DisableDelegatedAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DisableDelegatedAdminAccountResponse`
- **Result**: `Task<ApiResult<DisableDelegatedAdminAccountResponse, DisableDelegatedAdminAccountError>> DisableDelegatedAdminAccountAsResult(DisableDelegatedAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableDelegatedAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableDelegatedAdminAccountRequest` | `src/AmazonInspector/Requests/Delegatedadminaccounts/DisableDelegatedAdminAccountRequest.cs` |
| `DelegatedadminaccountsDisableRequest` | `src/AmazonInspector/Models/DelegatedadminaccountsDisableRequest.cs` |
| `DisableDelegatedAdminAccountResponse` | `src/AmazonInspector/Models/DisableDelegatedAdminAccountResponse.cs` |
| `DisableDelegatedAdminAccountError` | `src/AmazonInspector/Errors/DisableDelegatedAdminAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### EnableDelegatedAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `EnableDelegatedAdminAccount(EnableDelegatedAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `EnableDelegatedAdminAccountResponse`
- **Result**: `Task<ApiResult<EnableDelegatedAdminAccountResponse, EnableDelegatedAdminAccountError>> EnableDelegatedAdminAccountAsResult(EnableDelegatedAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableDelegatedAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableDelegatedAdminAccountRequest` | `src/AmazonInspector/Requests/Delegatedadminaccounts/EnableDelegatedAdminAccountRequest.cs` |
| `DelegatedadminaccountsEnableRequest` | `src/AmazonInspector/Models/DelegatedadminaccountsEnableRequest.cs` |
| `EnableDelegatedAdminAccountResponse` | `src/AmazonInspector/Models/EnableDelegatedAdminAccountResponse.cs` |
| `EnableDelegatedAdminAccountError` | `src/AmazonInspector/Errors/EnableDelegatedAdminAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetDelegatedAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `GetDelegatedAdminAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetDelegatedAdminAccountResponse`
- **Result**: `Task<ApiResult<GetDelegatedAdminAccountResponse, GetDelegatedAdminAccountError>> GetDelegatedAdminAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDelegatedAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDelegatedAdminAccountResponse` | `src/AmazonInspector/Models/GetDelegatedAdminAccountResponse.cs` |
| `GetDelegatedAdminAccountError` | `src/AmazonInspector/Errors/GetDelegatedAdminAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListDelegatedAdminAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `ListDelegatedAdminAccounts(ListDelegatedAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListDelegatedAdminAccountsResponse`
- **Result**: `Task<ApiResult<ListDelegatedAdminAccountsResponse, ListDelegatedAdminAccountsError>> ListDelegatedAdminAccountsAsResult(ListDelegatedAdminAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDelegatedAdminAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDelegatedAdminAccountsRequest` | `src/AmazonInspector/Requests/Delegatedadminaccounts/ListDelegatedAdminAccountsRequest.cs` |
| `DelegatedadminaccountsListRequest` | `src/AmazonInspector/Models/DelegatedadminaccountsListRequest.cs` |
| `ListDelegatedAdminAccountsResponse` | `src/AmazonInspector/Models/ListDelegatedAdminAccountsResponse.cs` |
| `ListDelegatedAdminAccountsError` | `src/AmazonInspector/Errors/ListDelegatedAdminAccountsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

