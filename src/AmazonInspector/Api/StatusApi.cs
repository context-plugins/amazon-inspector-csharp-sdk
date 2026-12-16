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
using AmazonInspector.Requests.StatusApi;

namespace AmazonInspector.Api;

public sealed class StatusApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal StatusApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Account Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetAccountStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetAccountStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the Amazon Inspector status of multiple Amazon Web Services accounts within your environment.
    /// </remarks>
    public Task<BatchGetAccountStatusResponse> BatchGetAccountStatus(BatchGetAccountStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/status/batch/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAccountStatusResponse>(),
            BatchGetAccountStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Account Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetAccountStatusResponse"/> of <see cref="BatchGetAccountStatusError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the Amazon Inspector status of multiple Amazon Web Services accounts within your environment.
    /// </remarks>
    public Task<ApiResult<BatchGetAccountStatusResponse, BatchGetAccountStatusError>> BatchGetAccountStatusAsResult(BatchGetAccountStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/status/batch/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetAccountStatusResponse>(),
            BatchGetAccountStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
