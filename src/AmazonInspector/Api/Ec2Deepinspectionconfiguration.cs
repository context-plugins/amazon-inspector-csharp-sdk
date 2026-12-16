using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonInspector.Core;
using AmazonInspector.Core.Exceptions;
using AmazonInspector.Core.Models;
using AmazonInspector.Core.Request;
using AmazonInspector.Core.Response;
using AmazonInspector.Errors;
using AmazonInspector.Models;
using AmazonInspector.Requests.Ec2Deepinspectionconfiguration;

namespace AmazonInspector.Api;

public sealed class Ec2Deepinspectionconfiguration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ec2Deepinspectionconfiguration(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Ec2Deep Inspection Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEc2DeepInspectionConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEc2DeepInspectionConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the activation status of Amazon Inspector deep inspection and custom paths associated with your account.
    /// </remarks>
    public Task<GetEc2DeepInspectionConfigurationResponse> GetEc2DeepInspectionConfiguration(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ec2deepinspectionconfiguration/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetEc2DeepInspectionConfigurationResponse>(),
            GetEc2DeepInspectionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Ec2Deep Inspection Configuration
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEc2DeepInspectionConfigurationResponse"/> of <see cref="GetEc2DeepInspectionConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Retrieves the activation status of Amazon Inspector deep inspection and custom paths associated with your account.
    /// </remarks>
    public Task<ApiResult<GetEc2DeepInspectionConfigurationResponse, GetEc2DeepInspectionConfigurationError>> GetEc2DeepInspectionConfigurationAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ec2deepinspectionconfiguration/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetEc2DeepInspectionConfigurationResponse>(),
            GetEc2DeepInspectionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Ec2Deep Inspection Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateEc2DeepInspectionConfigurationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEc2DeepInspectionConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Activates, deactivates Amazon Inspector deep inspection, or updates custom paths for your account.
    /// </remarks>
    public Task<UpdateEc2DeepInspectionConfigurationResponse> UpdateEc2DeepInspectionConfiguration(UpdateEc2DeepInspectionConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ec2deepinspectionconfiguration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEc2DeepInspectionConfigurationResponse>(),
            UpdateEc2DeepInspectionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Ec2Deep Inspection Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateEc2DeepInspectionConfigurationResponse"/> of <see cref="UpdateEc2DeepInspectionConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Activates, deactivates Amazon Inspector deep inspection, or updates custom paths for your account.
    /// </remarks>
    public Task<ApiResult<UpdateEc2DeepInspectionConfigurationResponse, UpdateEc2DeepInspectionConfigurationError>> UpdateEc2DeepInspectionConfigurationAsResult(UpdateEc2DeepInspectionConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ec2deepinspectionconfiguration/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEc2DeepInspectionConfigurationResponse>(),
            UpdateEc2DeepInspectionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Org Ec2Deep Inspection Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateOrgEc2DeepInspectionConfigurationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the Amazon Inspector deep inspection custom paths for your organization. You must be an Amazon Inspector delegated administrator to use this API.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateOrgEc2DeepInspectionConfiguration(UpdateOrgEc2DeepInspectionConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ec2deepinspectionconfiguration/org/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateOrgEc2DeepInspectionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Org Ec2Deep Inspection Configuration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="UpdateOrgEc2DeepInspectionConfigurationError"/> instance.</returns>
    /// <remarks>
    /// Updates the Amazon Inspector deep inspection custom paths for your organization. You must be an Amazon Inspector delegated administrator to use this API.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateOrgEc2DeepInspectionConfigurationError>> UpdateOrgEc2DeepInspectionConfigurationAsResult(UpdateOrgEc2DeepInspectionConfigurationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/ec2deepinspectionconfiguration/org/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateOrgEc2DeepInspectionConfigurationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
