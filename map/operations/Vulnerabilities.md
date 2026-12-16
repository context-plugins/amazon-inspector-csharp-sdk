<!-- Generated file — do not edit; regenerated with the SDK. -->

# Vulnerabilities — operations

Accessor: `client.Vulnerabilities` · Source: `src/AmazonInspector/Api/Vulnerabilities.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SearchVulnerabilities

- **Auth**: `options.Sigv4`
- **Signature**: `SearchVulnerabilities(SearchVulnerabilitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SearchVulnerabilitiesResponse`
- **Result**: `Task<ApiResult<SearchVulnerabilitiesResponse, SearchVulnerabilitiesError>> SearchVulnerabilitiesAsResult(SearchVulnerabilitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SearchVulnerabilitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchVulnerabilitiesRequest` | `src/AmazonInspector/Requests/Vulnerabilities/SearchVulnerabilitiesRequest.cs` |
| `VulnerabilitiesSearchRequest` | `src/AmazonInspector/Models/VulnerabilitiesSearchRequest.cs` |
| `SearchVulnerabilitiesResponse` | `src/AmazonInspector/Models/SearchVulnerabilitiesResponse.cs` |
| `SearchVulnerabilitiesError` | `src/AmazonInspector/Errors/SearchVulnerabilitiesError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

