<!-- Generated file — do not edit; regenerated with the SDK. -->

# UsageApi — operations

Accessor: `client.UsageApi` · Source: `src/AmazonInspector/Api/UsageApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListUsageTotals

- **Auth**: `options.Sigv4`
- **Signature**: `ListUsageTotals(ListUsageTotalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListUsageTotalsResponse`
- **Result**: `Task<ApiResult<ListUsageTotalsResponse, ListUsageTotalsError>> ListUsageTotalsAsResult(ListUsageTotalsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListUsageTotalsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUsageTotalsRequest` | `src/AmazonInspector/Requests/UsageApi/ListUsageTotalsRequest.cs` |
| `UsageListRequest` | `src/AmazonInspector/Models/UsageListRequest.cs` |
| `ListUsageTotalsResponse` | `src/AmazonInspector/Models/ListUsageTotalsResponse.cs` |
| `ListUsageTotalsError` | `src/AmazonInspector/Errors/ListUsageTotalsError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

