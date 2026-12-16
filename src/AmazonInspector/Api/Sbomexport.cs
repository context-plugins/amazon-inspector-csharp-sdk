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
using AmazonInspector.Requests.Sbomexport;

namespace AmazonInspector.Api;

public sealed class Sbomexport
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Sbomexport(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Sbom Export
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelSbomExportResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelSbomExportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a software bill of materials (SBOM) report.
    /// </remarks>
    public Task<CancelSbomExportResponse> CancelSbomExport(CancelSbomExportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sbomexport/cancel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelSbomExportResponse>(),
            CancelSbomExportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Sbom Export
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CancelSbomExportResponse"/> of <see cref="CancelSbomExportError"/> instance.</returns>
    /// <remarks>
    /// Cancels a software bill of materials (SBOM) report.
    /// </remarks>
    public Task<ApiResult<CancelSbomExportResponse, CancelSbomExportError>> CancelSbomExportAsResult(CancelSbomExportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sbomexport/cancel"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CancelSbomExportResponse>(),
            CancelSbomExportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Sbom Export
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSbomExportResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSbomExportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a software bill of materials (SBOM) report.
    /// </remarks>
    public Task<CreateSbomExportResponse> CreateSbomExport(CreateSbomExportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sbomexport/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSbomExportResponse>(),
            CreateSbomExportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Sbom Export
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSbomExportResponse"/> of <see cref="CreateSbomExportError"/> instance.</returns>
    /// <remarks>
    /// Creates a software bill of materials (SBOM) report.
    /// </remarks>
    public Task<ApiResult<CreateSbomExportResponse, CreateSbomExportError>> CreateSbomExportAsResult(CreateSbomExportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sbomexport/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSbomExportResponse>(),
            CreateSbomExportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sbom Export
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSbomExportResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSbomExportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets details of a software bill of materials (SBOM) report.
    /// </remarks>
    public Task<GetSbomExportResponse> GetSbomExport(GetSbomExportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sbomexport/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetSbomExportResponse>(),
            GetSbomExportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Sbom Export
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSbomExportResponse"/> of <see cref="GetSbomExportError"/> instance.</returns>
    /// <remarks>
    /// Gets details of a software bill of materials (SBOM) report.
    /// </remarks>
    public Task<ApiResult<GetSbomExportResponse, GetSbomExportError>> GetSbomExportAsResult(GetSbomExportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/sbomexport/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetSbomExportResponse>(),
            GetSbomExportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
