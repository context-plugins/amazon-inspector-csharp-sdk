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
using AmazonInspector.Requests.Cis;

namespace AmazonInspector.Api;

public sealed class Cis
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Cis(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Cis Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCisScanConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCisScanConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a CIS scan configuration.
    /// </remarks>
    public Task<CreateCisScanConfigurationResponse> CreateCisScanConfiguration(CreateCisScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cis/scan-configuration/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCisScanConfigurationResponse>(),
            CreateCisScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Cis Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCisScanConfigurationResponse"/> of <see cref="CreateCisScanConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Creates a CIS scan configuration.
    /// </remarks>
    public Task<ApiResult<CreateCisScanConfigurationResponse, CreateCisScanConfigurationError>> CreateCisScanConfigurationAsResult(CreateCisScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cis/scan-configuration/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCisScanConfigurationResponse>(),
            CreateCisScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Cis Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCisScanConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCisScanConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a CIS scan configuration.
    /// </remarks>
    public Task<DeleteCisScanConfigurationResponse> DeleteCisScanConfiguration(DeleteCisScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cis/scan-configuration/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteCisScanConfigurationResponse>(),
            DeleteCisScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Cis Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteCisScanConfigurationResponse"/> of <see cref="DeleteCisScanConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Deletes a CIS scan configuration.
    /// </remarks>
    public Task<ApiResult<DeleteCisScanConfigurationResponse, DeleteCisScanConfigurationError>> DeleteCisScanConfigurationAsResult(DeleteCisScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cis/scan-configuration/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteCisScanConfigurationResponse>(),
            DeleteCisScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cis Scan Report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCisScanReportResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCisScanReportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a CIS scan report.
    /// </remarks>
    public Task<GetCisScanReportResponse> GetCisScanReport(GetCisScanReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cis/scan/report/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCisScanReportResponse>(),
            GetCisScanReportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cis Scan Report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCisScanReportResponse"/> of <see cref="GetCisScanReportError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a CIS scan report.
    /// </remarks>
    public Task<ApiResult<GetCisScanReportResponse, GetCisScanReportError>> GetCisScanReportAsResult(GetCisScanReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cis/scan/report/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCisScanReportResponse>(),
            GetCisScanReportError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cis Scan Result Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCisScanResultDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCisScanResultDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves CIS scan result details.
    /// </remarks>
    public Task<GetCisScanResultDetailsResponse> GetCisScanResultDetails(GetCisScanResultDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cis/scan-result/details/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCisScanResultDetailsResponse>(),
            GetCisScanResultDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Cis Scan Result Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCisScanResultDetailsResponse"/> of <see cref="GetCisScanResultDetailsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves CIS scan result details.
    /// </remarks>
    public Task<ApiResult<GetCisScanResultDetailsResponse, GetCisScanResultDetailsError>> GetCisScanResultDetailsAsResult(GetCisScanResultDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cis/scan-result/details/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCisScanResultDetailsResponse>(),
            GetCisScanResultDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cis Scan Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCisScanConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCisScanConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists CIS scan configurations.
    /// </remarks>
    public Task<ListCisScanConfigurationsResponse> ListCisScanConfigurations(ListCisScanConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cis/scan-configuration/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCisScanConfigurationsResponse>(),
            ListCisScanConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cis Scan Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCisScanConfigurationsResponse"/> of <see cref="ListCisScanConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Lists CIS scan configurations.
    /// </remarks>
    public Task<ApiResult<ListCisScanConfigurationsResponse, ListCisScanConfigurationsError>> ListCisScanConfigurationsAsResult(ListCisScanConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cis/scan-configuration/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCisScanConfigurationsResponse>(),
            ListCisScanConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cis Scan Results Aggregated By Checks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCisScanResultsAggregatedByChecksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCisScanResultsAggregatedByChecksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists scan results aggregated by checks.
    /// </remarks>
    public Task<ListCisScanResultsAggregatedByChecksResponse> ListCisScanResultsAggregatedByChecks(ListCisScanResultsAggregatedByChecksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cis/scan-result/check/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCisScanResultsAggregatedByChecksResponse>(),
            ListCisScanResultsAggregatedByChecksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cis Scan Results Aggregated By Checks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCisScanResultsAggregatedByChecksResponse"/> of <see cref="ListCisScanResultsAggregatedByChecksError"/> instance.</returns>
    /// <remarks>
    /// Lists scan results aggregated by checks.
    /// </remarks>
    public Task<ApiResult<ListCisScanResultsAggregatedByChecksResponse, ListCisScanResultsAggregatedByChecksError>> ListCisScanResultsAggregatedByChecksAsResult(ListCisScanResultsAggregatedByChecksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cis/scan-result/check/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCisScanResultsAggregatedByChecksResponse>(),
            ListCisScanResultsAggregatedByChecksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cis Scan Results Aggregated By Target Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCisScanResultsAggregatedByTargetResourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCisScanResultsAggregatedByTargetResourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists scan results aggregated by a target resource.
    /// </remarks>
    public Task<ListCisScanResultsAggregatedByTargetResourceResponse> ListCisScanResultsAggregatedByTargetResource(ListCisScanResultsAggregatedByTargetResourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cis/scan-result/resource/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCisScanResultsAggregatedByTargetResourceResponse>(),
            ListCisScanResultsAggregatedByTargetResourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cis Scan Results Aggregated By Target Resource
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCisScanResultsAggregatedByTargetResourceResponse"/> of <see cref="ListCisScanResultsAggregatedByTargetResourceError"/> instance.</returns>
    /// <remarks>
    /// Lists scan results aggregated by a target resource.
    /// </remarks>
    public Task<ApiResult<ListCisScanResultsAggregatedByTargetResourceResponse, ListCisScanResultsAggregatedByTargetResourceError>> ListCisScanResultsAggregatedByTargetResourceAsResult(ListCisScanResultsAggregatedByTargetResourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cis/scan-result/resource/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCisScanResultsAggregatedByTargetResourceResponse>(),
            ListCisScanResultsAggregatedByTargetResourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cis Scans
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCisScansResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCisScansError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a CIS scan list.
    /// </remarks>
    public Task<ListCisScansResponse> ListCisScans(ListCisScansRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cis/scan/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCisScansResponse>(),
            ListCisScansError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Cis Scans
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCisScansResponse"/> of <see cref="ListCisScansError"/> instance.</returns>
    /// <remarks>
    /// Returns a CIS scan list.
    /// </remarks>
    public Task<ApiResult<ListCisScansResponse, ListCisScansError>> ListCisScansAsResult(ListCisScansRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cis/scan/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCisScansResponse>(),
            ListCisScansError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cis Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCisScanConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCisScanConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a CIS scan configuration.
    /// </remarks>
    public Task<UpdateCisScanConfigurationResponse> UpdateCisScanConfiguration(UpdateCisScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/cis/scan-configuration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCisScanConfigurationResponse>(),
            UpdateCisScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Cis Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateCisScanConfigurationResponse"/> of <see cref="UpdateCisScanConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates a CIS scan configuration.
    /// </remarks>
    public Task<ApiResult<UpdateCisScanConfigurationResponse, UpdateCisScanConfigurationError>> UpdateCisScanConfigurationAsResult(UpdateCisScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/cis/scan-configuration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCisScanConfigurationResponse>(),
            UpdateCisScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
