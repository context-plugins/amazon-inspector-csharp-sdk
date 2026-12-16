<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ec2Deepinspectionconfiguration — operations

Accessor: `client.Ec2Deepinspectionconfiguration` · Source: `src/AmazonInspector/Api/Ec2Deepinspectionconfiguration.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetEc2DeepInspectionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetEc2DeepInspectionConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetEc2DeepInspectionConfigurationResponse`
- **Result**: `Task<ApiResult<GetEc2DeepInspectionConfigurationResponse, GetEc2DeepInspectionConfigurationError>> GetEc2DeepInspectionConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEc2DeepInspectionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEc2DeepInspectionConfigurationResponse` | `src/AmazonInspector/Models/GetEc2DeepInspectionConfigurationResponse.cs` |
| `GetEc2DeepInspectionConfigurationError` | `src/AmazonInspector/Errors/GetEc2DeepInspectionConfigurationError.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonInspector/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### UpdateEc2DeepInspectionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEc2DeepInspectionConfiguration(UpdateEc2DeepInspectionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateEc2DeepInspectionConfigurationResponse`
- **Result**: `Task<ApiResult<UpdateEc2DeepInspectionConfigurationResponse, UpdateEc2DeepInspectionConfigurationError>> UpdateEc2DeepInspectionConfigurationAsResult(UpdateEc2DeepInspectionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEc2DeepInspectionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEc2DeepInspectionConfigurationRequest` | `src/AmazonInspector/Requests/Ec2Deepinspectionconfiguration/UpdateEc2DeepInspectionConfigurationRequest.cs` |
| `Ec2DeepinspectionconfigurationUpdateRequest` | `src/AmazonInspector/Models/Ec2DeepinspectionconfigurationUpdateRequest.cs` |
| `UpdateEc2DeepInspectionConfigurationResponse` | `src/AmazonInspector/Models/UpdateEc2DeepInspectionConfigurationResponse.cs` |
| `UpdateEc2DeepInspectionConfigurationError` | `src/AmazonInspector/Errors/UpdateEc2DeepInspectionConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### UpdateOrgEc2DeepInspectionConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOrgEc2DeepInspectionConfiguration(UpdateOrgEc2DeepInspectionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateOrgEc2DeepInspectionConfigurationError>> UpdateOrgEc2DeepInspectionConfigurationAsResult(UpdateOrgEc2DeepInspectionConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateOrgEc2DeepInspectionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOrgEc2DeepInspectionConfigurationRequest` | `src/AmazonInspector/Requests/Ec2Deepinspectionconfiguration/UpdateOrgEc2DeepInspectionConfigurationRequest.cs` |
| `Ec2DeepinspectionconfigurationOrgUpdateRequest` | `src/AmazonInspector/Models/Ec2DeepinspectionconfigurationOrgUpdateRequest.cs` |
| `UpdateOrgEc2DeepInspectionConfigurationError` | `src/AmazonInspector/Errors/UpdateOrgEc2DeepInspectionConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

