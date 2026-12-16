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
using AmazonInspector.Requests.FreetrialinfoApi;

namespace AmazonInspector.Api;

public sealed class FreetrialinfoApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FreetrialinfoApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Free Trial Info
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetFreeTrialInfoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetFreeTrialInfoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets free trial status for multiple Amazon Web Services accounts.
    /// </remarks>
    public Task<BatchGetFreeTrialInfoResponse> BatchGetFreeTrialInfo(BatchGetFreeTrialInfoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/freetrialinfo/batchget"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetFreeTrialInfoResponse>(),
            BatchGetFreeTrialInfoError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Free Trial Info
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchGetFreeTrialInfoResponse"/> of <see cref="BatchGetFreeTrialInfoError"/> instance.</returns>
    /// <remarks>
    /// Gets free trial status for multiple Amazon Web Services accounts.
    /// </remarks>
    public Task<ApiResult<BatchGetFreeTrialInfoResponse, BatchGetFreeTrialInfoError>> BatchGetFreeTrialInfoAsResult(BatchGetFreeTrialInfoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/freetrialinfo/batchget"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetFreeTrialInfoResponse>(),
            BatchGetFreeTrialInfoError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
