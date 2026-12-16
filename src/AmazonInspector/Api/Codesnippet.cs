using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonInspector.Core;
using AmazonInspector.Core.Exceptions;
using AmazonInspector.Core.Models;
using AmazonInspector.Core.Request;
using AmazonInspector.Core.Response;
using AmazonInspector.Errors;
using AmazonInspector.Models;
using AmazonInspector.Requests.Codesnippet;

namespace AmazonInspector.Api;

public sealed class Codesnippet
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Codesnippet(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Code Snippet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetCodeSnippetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetCodeSnippetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves code snippets from findings that Amazon Inspector detected code vulnerabilities in.
    /// </remarks>
    public Task<BatchGetCodeSnippetResponse> BatchGetCodeSnippet(BatchGetCodeSnippetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesnippet/batchget"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetCodeSnippetResponse>(),
            BatchGetCodeSnippetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Code Snippet
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetCodeSnippetResponse"/> of <see cref="BatchGetCodeSnippetError"/> instance.</returns>
    /// <remarks>
    /// Retrieves code snippets from findings that Amazon Inspector detected code vulnerabilities in.
    /// </remarks>
    public Task<ApiResult<BatchGetCodeSnippetResponse, BatchGetCodeSnippetError>> BatchGetCodeSnippetAsResult(BatchGetCodeSnippetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesnippet/batchget"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetCodeSnippetResponse>(),
            BatchGetCodeSnippetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
