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
using AmazonInspector.Requests.UsageApi;

namespace AmazonInspector.Api;

public sealed class UsageApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal UsageApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Usage Totals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListUsageTotalsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListUsageTotalsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the Amazon Inspector usage totals over the last 30 days.
    /// </remarks>
    public Task<ListUsageTotalsResponse> ListUsageTotals(ListUsageTotalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/usage/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListUsageTotalsResponse>(),
            ListUsageTotalsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Usage Totals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListUsageTotalsResponse"/> of <see cref="ListUsageTotalsError"/> instance.</returns>
    /// <remarks>
    /// Lists the Amazon Inspector usage totals over the last 30 days.
    /// </remarks>
    public Task<ApiResult<ListUsageTotalsResponse, ListUsageTotalsError>> ListUsageTotalsAsResult(ListUsageTotalsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/usage/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListUsageTotalsResponse>(),
            ListUsageTotalsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
