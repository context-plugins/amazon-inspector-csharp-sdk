<!-- Generated file — do not edit; regenerated with the SDK. -->

# Codesnippet — operations

Accessor: `client.Codesnippet` · Source: `src/AmazonInspector/Api/Codesnippet.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetCodeSnippet

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetCodeSnippet(BatchGetCodeSnippetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetCodeSnippetResponse`
- **Result**: `Task<ApiResult<BatchGetCodeSnippetResponse, BatchGetCodeSnippetError>> BatchGetCodeSnippetAsResult(BatchGetCodeSnippetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetCodeSnippetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetCodeSnippetRequest` | `src/AmazonInspector/Requests/Codesnippet/BatchGetCodeSnippetRequest.cs` |
| `CodesnippetBatchgetRequest` | `src/AmazonInspector/Models/CodesnippetBatchgetRequest.cs` |
| `BatchGetCodeSnippetResponse` | `src/AmazonInspector/Models/BatchGetCodeSnippetResponse.cs` |
| `BatchGetCodeSnippetError` | `src/AmazonInspector/Errors/BatchGetCodeSnippetError.cs` |
| `ValidationExceptionModel` | `src/AmazonInspector/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonInspector/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonInspector/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonInspector/Models/InternalServerException.cs` |

