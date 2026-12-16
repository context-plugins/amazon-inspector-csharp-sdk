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
using AmazonInspector.Requests.Ondemand;

namespace AmazonInspector.Api;

public sealed class Ondemand
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ondemand(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get On Demand Scan Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOnDemandScanStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOnDemandScanStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the status of a specific on-demand scan for a resource.
    /// </remarks>
    public Task<GetOnDemandScanStatusResponse> GetOnDemandScanStatus(GetOnDemandScanStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ondemand/scan/status"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetOnDemandScanStatusResponse>(),
            GetOnDemandScanStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get On Demand Scan Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetOnDemandScanStatusResponse"/> of <see cref="GetOnDemandScanStatusError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the status of a specific on-demand scan for a resource.
    /// </remarks>
    public Task<ApiResult<GetOnDemandScanStatusResponse, GetOnDemandScanStatusError>> GetOnDemandScanStatusAsResult(GetOnDemandScanStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ondemand/scan/status"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetOnDemandScanStatusResponse>(),
            GetOnDemandScanStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List On Demand Scans
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListOnDemandScansResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListOnDemandScansError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the on-demand scans for a resource.
    /// </remarks>
    public Task<ListOnDemandScansResponse> ListOnDemandScans(ListOnDemandScansRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ondemand/scans"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListOnDemandScansResponse>(),
            ListOnDemandScansError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List On Demand Scans
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListOnDemandScansResponse"/> of <see cref="ListOnDemandScansError"/> instance.</returns>
    /// <remarks>
    /// Lists the on-demand scans for a resource.
    /// </remarks>
    public Task<ApiResult<ListOnDemandScansResponse, ListOnDemandScansError>> ListOnDemandScansAsResult(ListOnDemandScansRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ondemand/scans"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListOnDemandScansResponse>(),
            ListOnDemandScansError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start On Demand Scan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartOnDemandScanResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartOnDemandScanError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an on-demand scan of the specified resource, such as an Amazon Machine Image (AMI).
    /// </remarks>
    public Task<StartOnDemandScanResponse> StartOnDemandScan(StartOnDemandScanRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ondemand/scan"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartOnDemandScanResponse>(),
            StartOnDemandScanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start On Demand Scan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartOnDemandScanResponse"/> of <see cref="StartOnDemandScanError"/> instance.</returns>
    /// <remarks>
    /// Starts an on-demand scan of the specified resource, such as an Amazon Machine Image (AMI).
    /// </remarks>
    public Task<ApiResult<StartOnDemandScanResponse, StartOnDemandScanError>> StartOnDemandScanAsResult(StartOnDemandScanRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ondemand/scan"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartOnDemandScanResponse>(),
            StartOnDemandScanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
