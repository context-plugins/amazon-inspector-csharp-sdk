<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConfigurationApi — operations

Accessor: `client.ConfigurationApi` · Source: `src/AmazonInspector/Api/ConfigurationApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetConfiguration(GetConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetConfigurationResponse`
- **Result**: `Task<ApiResult<GetConfigurationResponse, GetConfigurationError>> GetConfigurationAsResult(GetConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConfigurationRequest` | `src/AmazonInspector/Requests/ConfigurationApi/GetConfigurationRequest.cs` |
| `ConfigurationGetRequest` | `src/AmazonInspector/Models/ConfigurationGetRequest.cs` |
| `GetConfigurationResponse` | `src/AmazonInspector/Models/GetConfigurationResponse.cs` |
| `GetConfigurationError` | `src/AmazonInspector/Errors/GetConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### UpdateConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConfiguration(UpdateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateConfigurationError>> UpdateConfigurationAsResult(UpdateConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConfigurationRequest` | `src/AmazonInspector/Requests/ConfigurationApi/UpdateConfigurationRequest.cs` |
| `ConfigurationUpdateRequest` | `src/AmazonInspector/Models/ConfigurationUpdateRequest.cs` |
| `UpdateConfigurationError` | `src/AmazonInspector/Errors/UpdateConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonInspector/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

