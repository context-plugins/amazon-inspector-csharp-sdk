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
using AmazonInspector.Requests.Delegatedadminaccounts;

namespace AmazonInspector.Api;

public sealed class Delegatedadminaccounts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Delegatedadminaccounts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Disable Delegated Admin Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DisableDelegatedAdminAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisableDelegatedAdminAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disables the Amazon Inspector delegated administrator for your organization.
    /// </remarks>
    public Task<DisableDelegatedAdminAccountResponse> DisableDelegatedAdminAccount(DisableDelegatedAdminAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/delegatedadminaccounts/disable"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DisableDelegatedAdminAccountResponse>(),
            DisableDelegatedAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disable Delegated Admin Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DisableDelegatedAdminAccountResponse"/> of <see cref="DisableDelegatedAdminAccountError"/> instance.</returns>
    /// <remarks>
    /// Disables the Amazon Inspector delegated administrator for your organization.
    /// </remarks>
    public Task<ApiResult<DisableDelegatedAdminAccountResponse, DisableDelegatedAdminAccountError>> DisableDelegatedAdminAccountAsResult(DisableDelegatedAdminAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/delegatedadminaccounts/disable"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DisableDelegatedAdminAccountResponse>(),
            DisableDelegatedAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Delegated Admin Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EnableDelegatedAdminAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EnableDelegatedAdminAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables the Amazon Inspector delegated administrator for your Organizations organization.
    /// </remarks>
    public Task<EnableDelegatedAdminAccountResponse> EnableDelegatedAdminAccount(EnableDelegatedAdminAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/delegatedadminaccounts/enable"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EnableDelegatedAdminAccountResponse>(),
            EnableDelegatedAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enable Delegated Admin Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EnableDelegatedAdminAccountResponse"/> of <see cref="EnableDelegatedAdminAccountError"/> instance.</returns>
    /// <remarks>
    /// Enables the Amazon Inspector delegated administrator for your Organizations organization.
    /// </remarks>
    public Task<ApiResult<EnableDelegatedAdminAccountResponse, EnableDelegatedAdminAccountError>> EnableDelegatedAdminAccountAsResult(EnableDelegatedAdminAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/delegatedadminaccounts/enable"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EnableDelegatedAdminAccountResponse>(),
            EnableDelegatedAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Delegated Admin Account
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDelegatedAdminAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDelegatedAdminAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves information about the Amazon Inspector delegated administrator for your organization.
    /// </remarks>
    public Task<GetDelegatedAdminAccountResponse> GetDelegatedAdminAccount(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/delegatedadminaccounts/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetDelegatedAdminAccountResponse>(),
            GetDelegatedAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Delegated Admin Account
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDelegatedAdminAccountResponse"/> of <see cref="GetDelegatedAdminAccountError"/> instance.</returns>
    /// <remarks>
    /// Retrieves information about the Amazon Inspector delegated administrator for your organization.
    /// </remarks>
    public Task<ApiResult<GetDelegatedAdminAccountResponse, GetDelegatedAdminAccountError>> GetDelegatedAdminAccountAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/delegatedadminaccounts/get"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<GetDelegatedAdminAccountResponse>(),
            GetDelegatedAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Delegated Admin Accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDelegatedAdminAccountsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDelegatedAdminAccountsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists information about the Amazon Inspector delegated administrator of your organization.
    /// </remarks>
    public Task<ListDelegatedAdminAccountsResponse> ListDelegatedAdminAccounts(ListDelegatedAdminAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/delegatedadminaccounts/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDelegatedAdminAccountsResponse>(),
            ListDelegatedAdminAccountsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Delegated Admin Accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDelegatedAdminAccountsResponse"/> of <see cref="ListDelegatedAdminAccountsError"/> instance.</returns>
    /// <remarks>
    /// Lists information about the Amazon Inspector delegated administrator of your organization.
    /// </remarks>
    public Task<ApiResult<ListDelegatedAdminAccountsResponse, ListDelegatedAdminAccountsError>> ListDelegatedAdminAccountsAsResult(ListDelegatedAdminAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/delegatedadminaccounts/list"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDelegatedAdminAccountsResponse>(),
            ListDelegatedAdminAccountsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
