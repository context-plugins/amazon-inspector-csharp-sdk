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
using AmazonInspector.Requests.Filters;

namespace AmazonInspector.Api;

public sealed class Filters
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Filters(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateFilterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateFilterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a filter resource using specified filter criteria. When the filter action is set to SUPPRESS this action creates a suppression rule.
    /// </remarks>
    public Task<CreateFilterResponse> CreateFilter(CreateFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/filters/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFilterResponse>(),
            CreateFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateFilterResponse"/> of <see cref="CreateFilterError"/> instance.</returns>
    /// <remarks>
    /// Creates a filter resource using specified filter criteria. When the filter action is set to SUPPRESS this action creates a suppression rule.
    /// </remarks>
    public Task<ApiResult<CreateFilterResponse, CreateFilterError>> CreateFilterAsResult(CreateFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/filters/create"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateFilterResponse>(),
            CreateFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteFilterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFilterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a filter resource.
    /// </remarks>
    public Task<DeleteFilterResponse> DeleteFilter(DeleteFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/filters/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteFilterResponse>(),
            DeleteFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteFilterResponse"/> of <see cref="DeleteFilterError"/> instance.</returns>
    /// <remarks>
    /// Deletes a filter resource.
    /// </remarks>
    public Task<ApiResult<DeleteFilterResponse, DeleteFilterError>> DeleteFilterAsResult(DeleteFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/filters/delete"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DeleteFilterResponse>(),
            DeleteFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Filters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListFiltersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFiltersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the filters associated with your account.
    /// </remarks>
    public Task<ListFiltersResponse> ListFilters(ListFiltersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/filters/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListFiltersResponse>(),
            ListFiltersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Filters
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListFiltersResponse"/> of <see cref="ListFiltersError"/> instance.</returns>
    /// <remarks>
    /// Lists the filters associated with your account.
    /// </remarks>
    public Task<ApiResult<ListFiltersResponse, ListFiltersError>> ListFiltersAsResult(ListFiltersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/filters/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListFiltersResponse>(),
            ListFiltersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateFilterResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFilterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Specifies the action that is to be applied to the findings that match the filter.
    /// </remarks>
    public Task<UpdateFilterResponse> UpdateFilter(UpdateFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/filters/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFilterResponse>(),
            UpdateFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Filter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateFilterResponse"/> of <see cref="UpdateFilterError"/> instance.</returns>
    /// <remarks>
    /// Specifies the action that is to be applied to the findings that match the filter.
    /// </remarks>
    public Task<ApiResult<UpdateFilterResponse, UpdateFilterError>> UpdateFilterAsResult(UpdateFilterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/filters/update"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateFilterResponse>(),
            UpdateFilterError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
