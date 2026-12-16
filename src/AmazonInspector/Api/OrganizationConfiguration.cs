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
using AmazonInspector.Requests.OrganizationConfiguration;

namespace AmazonInspector.Api;

public sealed class OrganizationConfiguration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal OrganizationConfiguration(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Organization Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeOrganizationConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeOrganizationConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describe Amazon Inspector configuration settings for an Amazon Web Services organization.
    /// </remarks>
    public Task<DescribeOrganizationConfigurationResponse> DescribeOrganizationConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/organizationconfiguration/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeOrganizationConfigurationResponse>(),
            DescribeOrganizationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Organization Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeOrganizationConfigurationResponse"/> of <see cref="DescribeOrganizationConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Describe Amazon Inspector configuration settings for an Amazon Web Services organization.
    /// </remarks>
    public Task<ApiResult<DescribeOrganizationConfigurationResponse, DescribeOrganizationConfigurationError>> DescribeOrganizationConfigurationAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/organizationconfiguration/describe"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeOrganizationConfigurationResponse>(),
            DescribeOrganizationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Organization Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateOrganizationConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateOrganizationConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the configurations for your Amazon Inspector organization.
    /// </remarks>
    public Task<UpdateOrganizationConfigurationResponse> UpdateOrganizationConfiguration(UpdateOrganizationConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/organizationconfiguration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateOrganizationConfigurationResponse>(),
            UpdateOrganizationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Organization Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateOrganizationConfigurationResponse"/> of <see cref="UpdateOrganizationConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates the configurations for your Amazon Inspector organization.
    /// </remarks>
    public Task<ApiResult<UpdateOrganizationConfigurationResponse, UpdateOrganizationConfigurationError>> UpdateOrganizationConfigurationAsResult(UpdateOrganizationConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/organizationconfiguration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateOrganizationConfigurationResponse>(),
            UpdateOrganizationConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
