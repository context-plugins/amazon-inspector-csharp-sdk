<!-- Generated file — do not edit; regenerated with the SDK. -->

# Ec2Deepinspectionstatus — operations

Accessor: `client.Ec2Deepinspectionstatus` · Source: `src/AmazonInspector/Api/Ec2Deepinspectionstatus.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetMemberEc2DeepInspectionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetMemberEc2DeepInspectionStatus(BatchGetMemberEc2DeepInspectionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetMemberEc2DeepInspectionStatusResponse`
- **Result**: `Task<ApiResult<BatchGetMemberEc2DeepInspectionStatusResponse, BatchGetMemberEc2DeepInspectionStatusError>> BatchGetMemberEc2DeepInspectionStatusAsResult(BatchGetMemberEc2DeepInspectionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetMemberEc2DeepInspectionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetMemberEc2DeepInspectionStatusRequest` | `src/AmazonInspector/Requests/Ec2Deepinspectionstatus/BatchGetMemberEc2DeepInspectionStatusRequest.cs` |
| `Ec2DeepinspectionstatusMemberBatchGetRequest` | `src/AmazonInspector/Models/Ec2DeepinspectionstatusMemberBatchGetRequest.cs` |
| `BatchGetMemberEc2DeepInspectionStatusResponse` | `src/AmazonInspector/Models/BatchGetMemberEc2DeepInspectionStatusResponse.cs` |
| `BatchGetMemberEc2DeepInspectionStatusError` | `src/AmazonInspector/Errors/BatchGetMemberEc2DeepInspectionStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

### BatchUpdateMemberEc2DeepInspectionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `BatchUpdateMemberEc2DeepInspectionStatus(BatchUpdateMemberEc2DeepInspectionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchUpdateMemberEc2DeepInspectionStatusResponse`
- **Result**: `Task<ApiResult<BatchUpdateMemberEc2DeepInspectionStatusResponse, BatchUpdateMemberEc2DeepInspectionStatusError>> BatchUpdateMemberEc2DeepInspectionStatusAsResult(BatchUpdateMemberEc2DeepInspectionStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchUpdateMemberEc2DeepInspectionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchUpdateMemberEc2DeepInspectionStatusRequest` | `src/AmazonInspector/Requests/Ec2Deepinspectionstatus/BatchUpdateMemberEc2DeepInspectionStatusRequest.cs` |
| `Ec2DeepinspectionstatusMemberBatchUpdateRequest` | `src/AmazonInspector/Models/Ec2DeepinspectionstatusMemberBatchUpdateRequest.cs` |
| `BatchUpdateMemberEc2DeepInspectionStatusResponse` | `src/AmazonInspector/Models/BatchUpdateMemberEc2DeepInspectionStatusResponse.cs` |
| `BatchUpdateMemberEc2DeepInspectionStatusError` | `src/AmazonInspector/Errors/BatchUpdateMemberEc2DeepInspectionStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

