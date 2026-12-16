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
using AmazonInspector.Requests.Reporting;

namespace AmazonInspector.Api;

public sealed class Reporting
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Reporting(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Findings Report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelFindingsReportResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelFindingsReportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels the given findings report.
    /// </remarks>
    public Task<CancelFindingsReportResponse> CancelFindingsReport(CancelFindingsReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reporting/cancel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelFindingsReportResponse>(),
            CancelFindingsReportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Findings Report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CancelFindingsReportResponse"/> of <see cref="CancelFindingsReportError"/> instance.</returns>
    /// <remarks>
    /// Cancels the given findings report.
    /// </remarks>
    public Task<ApiResult<CancelFindingsReportResponse, CancelFindingsReportError>> CancelFindingsReportAsResult(CancelFindingsReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reporting/cancel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelFindingsReportResponse>(),
            CancelFindingsReportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Findings Report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateFindingsReportResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFindingsReportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a finding report. By default only ACTIVE findings are returned in the report. To see SUPRESSED or CLOSED findings you must specify a value for the findingStatus filter criteria.
    /// </remarks>
    public Task<CreateFindingsReportResponse> CreateFindingsReport(CreateFindingsReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reporting/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFindingsReportResponse>(),
            CreateFindingsReportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Findings Report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateFindingsReportResponse"/> of <see cref="CreateFindingsReportError"/> instance.</returns>
    /// <remarks>
    /// Creates a finding report. By default only ACTIVE findings are returned in the report. To see SUPRESSED or CLOSED findings you must specify a value for the findingStatus filter criteria.
    /// </remarks>
    public Task<ApiResult<CreateFindingsReportResponse, CreateFindingsReportError>> CreateFindingsReportAsResult(CreateFindingsReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reporting/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFindingsReportResponse>(),
            CreateFindingsReportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Findings Report Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetFindingsReportStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFindingsReportStatus2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the status of a findings report.
    /// </remarks>
    public Task<GetFindingsReportStatusResponse> GetFindingsReportStatus2(GetFindingsReportStatus2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/reporting/status/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetFindingsReportStatusResponse>(),
            GetFindingsReportStatus2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Findings Report Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetFindingsReportStatusResponse"/> of <see cref="GetFindingsReportStatus2Error"/> instance.</returns>
    /// <remarks>
    /// Gets the status of a findings report.
    /// </remarks>
    public Task<ApiResult<GetFindingsReportStatusResponse, GetFindingsReportStatus2Error>> GetFindingsReportStatus2AsResult(GetFindingsReportStatus2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/reporting/status/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetFindingsReportStatusResponse>(),
            GetFindingsReportStatus2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
