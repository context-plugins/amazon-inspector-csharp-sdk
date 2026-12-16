<!-- Generated file — do not edit; regenerated with the SDK. -->

# Members — operations

Accessor: `client.Members` · Source: `src/AmazonInspector/Api/Members.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateMember

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateMember(AssociateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AssociateMemberResponse`
- **Result**: `Task<ApiResult<AssociateMemberResponse, AssociateMemberError>> AssociateMemberAsResult(AssociateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateMemberRequest` | `src/AmazonInspector/Requests/Members/AssociateMemberRequest.cs` |
| `MembersAssociateRequest` | `src/AmazonInspector/Models/MembersAssociateRequest.cs` |
| `AssociateMemberResponse` | `src/AmazonInspector/Models/AssociateMemberResponse.cs` |
| `AssociateMemberError` | `src/AmazonInspector/Errors/AssociateMemberError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonInspector/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### DisassociateMember

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateMember(DisassociateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DisassociateMemberResponse`
- **Result**: `Task<ApiResult<DisassociateMemberResponse, DisassociateMemberError>> DisassociateMemberAsResult(DisassociateMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateMemberRequest` | `src/AmazonInspector/Requests/Members/DisassociateMemberRequest.cs` |
| `MembersDisassociateRequest` | `src/AmazonInspector/Models/MembersDisassociateRequest.cs` |
| `DisassociateMemberResponse` | `src/AmazonInspector/Models/DisassociateMemberResponse.cs` |
| `DisassociateMemberError` | `src/AmazonInspector/Errors/DisassociateMemberError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### GetMember

- **Auth**: `options.Sigv4`
- **Signature**: `GetMember(GetMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetMemberResponse`
- **Result**: `Task<ApiResult<GetMemberResponse, GetMemberError>> GetMemberAsResult(GetMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMemberRequest` | `src/AmazonInspector/Requests/Members/GetMemberRequest.cs` |
| `MembersGetRequest` | `src/AmazonInspector/Models/MembersGetRequest.cs` |
| `GetMemberResponse` | `src/AmazonInspector/Models/GetMemberResponse.cs` |
| `GetMemberError` | `src/AmazonInspector/Errors/GetMemberError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### ListMembers

- **Auth**: `options.Sigv4`
- **Signature**: `ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListMembersResponse`
- **Result**: `Task<ApiResult<ListMembersResponse, ListMembersError>> ListMembersAsResult(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMembersRequest` | `src/AmazonInspector/Requests/Members/ListMembersRequest.cs` |
| `MembersListRequest` | `src/AmazonInspector/Models/MembersListRequest.cs` |
| `ListMembersResponse` | `src/AmazonInspector/Models/ListMembersResponse.cs` |
| `ListMembersError` | `src/AmazonInspector/Errors/ListMembersError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

