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
using AmazonInspector.Requests.Codesecurity;

namespace AmazonInspector.Api;

public sealed class Codesecurity
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Codesecurity(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Associate Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchAssociateCodeSecurityScanConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchAssociateCodeSecurityScanConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates multiple code repositories with an Amazon Inspector code security scan configuration.
    /// </remarks>
    public Task<BatchAssociateCodeSecurityScanConfigurationResponse> BatchAssociateCodeSecurityScanConfiguration(BatchAssociateCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan-configuration/batch/associate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateCodeSecurityScanConfigurationResponse>(),
            BatchAssociateCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Associate Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchAssociateCodeSecurityScanConfigurationResponse"/> of <see cref="BatchAssociateCodeSecurityScanConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Associates multiple code repositories with an Amazon Inspector code security scan configuration.
    /// </remarks>
    public Task<ApiResult<BatchAssociateCodeSecurityScanConfigurationResponse, BatchAssociateCodeSecurityScanConfigurationError>> BatchAssociateCodeSecurityScanConfigurationAsResult(BatchAssociateCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan-configuration/batch/associate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateCodeSecurityScanConfigurationResponse>(),
            BatchAssociateCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDisassociateCodeSecurityScanConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDisassociateCodeSecurityScanConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates multiple code repositories from an Amazon Inspector code security scan configuration.
    /// </remarks>
    public Task<BatchDisassociateCodeSecurityScanConfigurationResponse> BatchDisassociateCodeSecurityScanConfiguration(BatchDisassociateCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan-configuration/batch/disassociate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateCodeSecurityScanConfigurationResponse>(),
            BatchDisassociateCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDisassociateCodeSecurityScanConfigurationResponse"/> of <see cref="BatchDisassociateCodeSecurityScanConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Disassociates multiple code repositories from an Amazon Inspector code security scan configuration.
    /// </remarks>
    public Task<ApiResult<BatchDisassociateCodeSecurityScanConfigurationResponse, BatchDisassociateCodeSecurityScanConfigurationError>> BatchDisassociateCodeSecurityScanConfigurationAsResult(BatchDisassociateCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan-configuration/batch/disassociate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateCodeSecurityScanConfigurationResponse>(),
            BatchDisassociateCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Code Security Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCodeSecurityIntegrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCodeSecurityIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a code security integration with a source code repository provider. After calling the CreateCodeSecurityIntegration operation, you complete authentication and authorization with your provider. Next you call the UpdateCodeSecurityIntegration operation to provide the details to complete the integration setup
    /// </remarks>
    public Task<CreateCodeSecurityIntegrationResponse> CreateCodeSecurityIntegration(CreateCodeSecurityIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/integration/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCodeSecurityIntegrationResponse>(),
            CreateCodeSecurityIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Code Security Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCodeSecurityIntegrationResponse"/> of <see cref="CreateCodeSecurityIntegrationError"/> instance.</returns>
    /// <remarks>
    /// Creates a code security integration with a source code repository provider. After calling the CreateCodeSecurityIntegration operation, you complete authentication and authorization with your provider. Next you call the UpdateCodeSecurityIntegration operation to provide the details to complete the integration setup
    /// </remarks>
    public Task<ApiResult<CreateCodeSecurityIntegrationResponse, CreateCodeSecurityIntegrationError>> CreateCodeSecurityIntegrationAsResult(CreateCodeSecurityIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/integration/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCodeSecurityIntegrationResponse>(),
            CreateCodeSecurityIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCodeSecurityScanConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCodeSecurityScanConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a scan configuration for code security scanning.
    /// </remarks>
    public Task<CreateCodeSecurityScanConfigurationResponse> CreateCodeSecurityScanConfiguration(CreateCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan-configuration/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCodeSecurityScanConfigurationResponse>(),
            CreateCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateCodeSecurityScanConfigurationResponse"/> of <see cref="CreateCodeSecurityScanConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Creates a scan configuration for code security scanning.
    /// </remarks>
    public Task<ApiResult<CreateCodeSecurityScanConfigurationResponse, CreateCodeSecurityScanConfigurationError>> CreateCodeSecurityScanConfigurationAsResult(CreateCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan-configuration/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCodeSecurityScanConfigurationResponse>(),
            CreateCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Code Security Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCodeSecurityIntegrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCodeSecurityIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a code security integration.
    /// </remarks>
    public Task<DeleteCodeSecurityIntegrationResponse> DeleteCodeSecurityIntegration(DeleteCodeSecurityIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/integration/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteCodeSecurityIntegrationResponse>(),
            DeleteCodeSecurityIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Code Security Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteCodeSecurityIntegrationResponse"/> of <see cref="DeleteCodeSecurityIntegrationError"/> instance.</returns>
    /// <remarks>
    /// Deletes a code security integration.
    /// </remarks>
    public Task<ApiResult<DeleteCodeSecurityIntegrationResponse, DeleteCodeSecurityIntegrationError>> DeleteCodeSecurityIntegrationAsResult(DeleteCodeSecurityIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/integration/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteCodeSecurityIntegrationResponse>(),
            DeleteCodeSecurityIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteCodeSecurityScanConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCodeSecurityScanConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a code security scan configuration.
    /// </remarks>
    public Task<DeleteCodeSecurityScanConfigurationResponse> DeleteCodeSecurityScanConfiguration(DeleteCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan-configuration/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteCodeSecurityScanConfigurationResponse>(),
            DeleteCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteCodeSecurityScanConfigurationResponse"/> of <see cref="DeleteCodeSecurityScanConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Deletes a code security scan configuration.
    /// </remarks>
    public Task<ApiResult<DeleteCodeSecurityScanConfigurationResponse, DeleteCodeSecurityScanConfigurationError>> DeleteCodeSecurityScanConfigurationAsResult(DeleteCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan-configuration/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteCodeSecurityScanConfigurationResponse>(),
            DeleteCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Code Security Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCodeSecurityIntegrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCodeSecurityIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a code security integration.
    /// </remarks>
    public Task<GetCodeSecurityIntegrationResponse> GetCodeSecurityIntegration(GetCodeSecurityIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/integration/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCodeSecurityIntegrationResponse>(),
            GetCodeSecurityIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Code Security Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCodeSecurityIntegrationResponse"/> of <see cref="GetCodeSecurityIntegrationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a code security integration.
    /// </remarks>
    public Task<ApiResult<GetCodeSecurityIntegrationResponse, GetCodeSecurityIntegrationError>> GetCodeSecurityIntegrationAsResult(GetCodeSecurityIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/integration/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCodeSecurityIntegrationResponse>(),
            GetCodeSecurityIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Code Security Scan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCodeSecurityScanResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCodeSecurityScanError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a specific code security scan.
    /// </remarks>
    public Task<GetCodeSecurityScanResponse> GetCodeSecurityScan(GetCodeSecurityScanRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCodeSecurityScanResponse>(),
            GetCodeSecurityScanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Code Security Scan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCodeSecurityScanResponse"/> of <see cref="GetCodeSecurityScanError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a specific code security scan.
    /// </remarks>
    public Task<ApiResult<GetCodeSecurityScanResponse, GetCodeSecurityScanError>> GetCodeSecurityScanAsResult(GetCodeSecurityScanRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCodeSecurityScanResponse>(),
            GetCodeSecurityScanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCodeSecurityScanConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCodeSecurityScanConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about a code security scan configuration.
    /// </remarks>
    public Task<GetCodeSecurityScanConfigurationResponse> GetCodeSecurityScanConfiguration(GetCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan-configuration/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCodeSecurityScanConfigurationResponse>(),
            GetCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetCodeSecurityScanConfigurationResponse"/> of <see cref="GetCodeSecurityScanConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about a code security scan configuration.
    /// </remarks>
    public Task<ApiResult<GetCodeSecurityScanConfigurationResponse, GetCodeSecurityScanConfigurationError>> GetCodeSecurityScanConfigurationAsResult(GetCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan-configuration/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetCodeSecurityScanConfigurationResponse>(),
            GetCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Code Security Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCodeSecurityIntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCodeSecurityIntegrationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all code security integrations in your account.
    /// </remarks>
    public Task<ListCodeSecurityIntegrationsResponse> ListCodeSecurityIntegrations(ListCodeSecurityIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/integration/list"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListCodeSecurityIntegrationsResponse>(),
            ListCodeSecurityIntegrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Code Security Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCodeSecurityIntegrationsResponse"/> of <see cref="ListCodeSecurityIntegrationsError"/> instance.</returns>
    /// <remarks>
    /// Lists all code security integrations in your account.
    /// </remarks>
    public Task<ApiResult<ListCodeSecurityIntegrationsResponse, ListCodeSecurityIntegrationsError>> ListCodeSecurityIntegrationsAsResult(ListCodeSecurityIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/integration/list"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListCodeSecurityIntegrationsResponse>(),
            ListCodeSecurityIntegrationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Code Security Scan Configuration Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCodeSecurityScanConfigurationAssociationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCodeSecurityScanConfigurationAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the associations between code repositories and Amazon Inspector code security scan configurations.
    /// </remarks>
    public Task<ListCodeSecurityScanConfigurationAssociationsResponse> ListCodeSecurityScanConfigurationAssociations(ListCodeSecurityScanConfigurationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan-configuration/associations/list"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCodeSecurityScanConfigurationAssociationsResponse>(),
            ListCodeSecurityScanConfigurationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Code Security Scan Configuration Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCodeSecurityScanConfigurationAssociationsResponse"/> of <see cref="ListCodeSecurityScanConfigurationAssociationsError"/> instance.</returns>
    /// <remarks>
    /// Lists the associations between code repositories and Amazon Inspector code security scan configurations.
    /// </remarks>
    public Task<ApiResult<ListCodeSecurityScanConfigurationAssociationsResponse, ListCodeSecurityScanConfigurationAssociationsError>> ListCodeSecurityScanConfigurationAssociationsAsResult(ListCodeSecurityScanConfigurationAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan-configuration/associations/list"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListCodeSecurityScanConfigurationAssociationsResponse>(),
            ListCodeSecurityScanConfigurationAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Code Security Scan Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCodeSecurityScanConfigurationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCodeSecurityScanConfigurationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all code security scan configurations in your account.
    /// </remarks>
    public Task<ListCodeSecurityScanConfigurationsResponse> ListCodeSecurityScanConfigurations(ListCodeSecurityScanConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan-configuration/list"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListCodeSecurityScanConfigurationsResponse>(),
            ListCodeSecurityScanConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Code Security Scan Configurations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListCodeSecurityScanConfigurationsResponse"/> of <see cref="ListCodeSecurityScanConfigurationsError"/> instance.</returns>
    /// <remarks>
    /// Lists all code security scan configurations in your account.
    /// </remarks>
    public Task<ApiResult<ListCodeSecurityScanConfigurationsResponse, ListCodeSecurityScanConfigurationsError>> ListCodeSecurityScanConfigurationsAsResult(ListCodeSecurityScanConfigurationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan-configuration/list"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ListCodeSecurityScanConfigurationsResponse>(),
            ListCodeSecurityScanConfigurationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Code Security Scan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartCodeSecurityScanResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartCodeSecurityScanError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Initiates a code security scan on a specified repository.
    /// </remarks>
    public Task<StartCodeSecurityScanResponse> StartCodeSecurityScan(StartCodeSecurityScanRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan/start"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartCodeSecurityScanResponse>(),
            StartCodeSecurityScanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Code Security Scan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartCodeSecurityScanResponse"/> of <see cref="StartCodeSecurityScanError"/> instance.</returns>
    /// <remarks>
    /// Initiates a code security scan on a specified repository.
    /// </remarks>
    public Task<ApiResult<StartCodeSecurityScanResponse, StartCodeSecurityScanError>> StartCodeSecurityScanAsResult(StartCodeSecurityScanRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan/start"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartCodeSecurityScanResponse>(),
            StartCodeSecurityScanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Code Security Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCodeSecurityIntegrationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCodeSecurityIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing code security integration. After calling the CreateCodeSecurityIntegration operation, you complete authentication and authorization with your provider. Next you call the UpdateCodeSecurityIntegration operation to provide the details to complete the integration setup
    /// </remarks>
    public Task<UpdateCodeSecurityIntegrationResponse> UpdateCodeSecurityIntegration(UpdateCodeSecurityIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/integration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCodeSecurityIntegrationResponse>(),
            UpdateCodeSecurityIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Code Security Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateCodeSecurityIntegrationResponse"/> of <see cref="UpdateCodeSecurityIntegrationError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing code security integration. After calling the CreateCodeSecurityIntegration operation, you complete authentication and authorization with your provider. Next you call the UpdateCodeSecurityIntegration operation to provide the details to complete the integration setup
    /// </remarks>
    public Task<ApiResult<UpdateCodeSecurityIntegrationResponse, UpdateCodeSecurityIntegrationError>> UpdateCodeSecurityIntegrationAsResult(UpdateCodeSecurityIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/integration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCodeSecurityIntegrationResponse>(),
            UpdateCodeSecurityIntegrationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCodeSecurityScanConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCodeSecurityScanConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing code security scan configuration.
    /// </remarks>
    public Task<UpdateCodeSecurityScanConfigurationResponse> UpdateCodeSecurityScanConfiguration(UpdateCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/codesecurity/scan-configuration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCodeSecurityScanConfigurationResponse>(),
            UpdateCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Code Security Scan Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateCodeSecurityScanConfigurationResponse"/> of <see cref="UpdateCodeSecurityScanConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates an existing code security scan configuration.
    /// </remarks>
    public Task<ApiResult<UpdateCodeSecurityScanConfigurationResponse, UpdateCodeSecurityScanConfigurationError>> UpdateCodeSecurityScanConfigurationAsResult(UpdateCodeSecurityScanConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/codesecurity/scan-configuration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCodeSecurityScanConfigurationResponse>(),
            UpdateCodeSecurityScanConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
