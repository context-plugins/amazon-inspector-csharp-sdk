<!-- Generated file — do not edit; regenerated with the SDK. -->

# Cissession — operations

Accessor: `client.Cissession` · Source: `src/AmazonInspector/Api/Cissession.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SendCisSessionHealth

- **Auth**: `options.Sigv4`
- **Signature**: `SendCisSessionHealth(SendCisSessionHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, SendCisSessionHealthError>> SendCisSessionHealthAsResult(SendCisSessionHealthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendCisSessionHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendCisSessionHealthRequest` | `src/AmazonInspector/Requests/Cissession/SendCisSessionHealthRequest.cs` |
| `CissessionHealthSendRequest` | `src/AmazonInspector/Models/CissessionHealthSendRequest.cs` |
| `SendCisSessionHealthError` | `src/AmazonInspector/Errors/SendCisSessionHealthError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### SendCisSessionTelemetry

- **Auth**: `options.Sigv4`
- **Signature**: `SendCisSessionTelemetry(SendCisSessionTelemetryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, SendCisSessionTelemetryError>> SendCisSessionTelemetryAsResult(SendCisSessionTelemetryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendCisSessionTelemetryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendCisSessionTelemetryRequest` | `src/AmazonInspector/Requests/Cissession/SendCisSessionTelemetryRequest.cs` |
| `CissessionTelemetrySendRequest` | `src/AmazonInspector/Models/CissessionTelemetrySendRequest.cs` |
| `SendCisSessionTelemetryError` | `src/AmazonInspector/Errors/SendCisSessionTelemetryError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### StartCisSession

- **Auth**: `options.Sigv4`
- **Signature**: `StartCisSession(StartCisSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartCisSessionError>> StartCisSessionAsResult(StartCisSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartCisSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartCisSessionRequest` | `src/AmazonInspector/Requests/Cissession/StartCisSessionRequest.cs` |
| `CissessionStartRequest` | `src/AmazonInspector/Models/CissessionStartRequest.cs` |
| `StartCisSessionError` | `src/AmazonInspector/Errors/StartCisSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### StopCisSession

- **Auth**: `options.Sigv4`
- **Signature**: `StopCisSession(StopCisSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopCisSessionError>> StopCisSessionAsResult(StopCisSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopCisSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopCisSessionRequest` | `src/AmazonInspector/Requests/Cissession/StopCisSessionRequest.cs` |
| `CissessionStopRequest` | `src/AmazonInspector/Models/CissessionStopRequest.cs` |
| `StopCisSessionError` | `src/AmazonInspector/Errors/StopCisSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

