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
using AmazonInspector.Requests.Coverage;

namespace AmazonInspector.Api;

public sealed class Coverage
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Coverage(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Coverage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCoverageResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCoverageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists coverage details for your environment.
    /// </remarks>
    public Task<ListCoverageResponse> ListCoverage(ListCoverageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/coverage/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCoverageResponse>(),
            ListCoverageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Coverage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCoverageResponse"/> of <see cref="ListCoverageError"/> instance.</returns>
    /// <remarks>
    /// Lists coverage details for your environment.
    /// </remarks>
    public Task<ApiResult<ListCoverageResponse, ListCoverageError>> ListCoverageAsResult(ListCoverageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/coverage/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCoverageResponse>(),
            ListCoverageError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Coverage Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCoverageStatisticsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCoverageStatisticsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists Amazon Inspector coverage statistics for your environment.
    /// </remarks>
    public Task<ListCoverageStatisticsResponse> ListCoverageStatistics(ListCoverageStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/coverage/statistics/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCoverageStatisticsResponse>(),
            ListCoverageStatisticsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Coverage Statistics
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCoverageStatisticsResponse"/> of <see cref="ListCoverageStatisticsError"/> instance.</returns>
    /// <remarks>
    /// Lists Amazon Inspector coverage statistics for your environment.
    /// </remarks>
    public Task<ApiResult<ListCoverageStatisticsResponse, ListCoverageStatisticsError>> ListCoverageStatisticsAsResult(ListCoverageStatisticsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/coverage/statistics/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCoverageStatisticsResponse>(),
            ListCoverageStatisticsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
