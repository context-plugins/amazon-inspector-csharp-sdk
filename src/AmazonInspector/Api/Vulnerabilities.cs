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
using AmazonInspector.Requests.Vulnerabilities;

namespace AmazonInspector.Api;

public sealed class Vulnerabilities
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Vulnerabilities(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Search Vulnerabilities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchVulnerabilitiesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchVulnerabilitiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists Amazon Inspector coverage details for a specific vulnerability.
    /// </remarks>
    public Task<SearchVulnerabilitiesResponse> SearchVulnerabilities(SearchVulnerabilitiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/vulnerabilities/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchVulnerabilitiesResponse>(),
            SearchVulnerabilitiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search Vulnerabilities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SearchVulnerabilitiesResponse"/> of <see cref="SearchVulnerabilitiesError"/> instance.</returns>
    /// <remarks>
    /// Lists Amazon Inspector coverage details for a specific vulnerability.
    /// </remarks>
    public Task<ApiResult<SearchVulnerabilitiesResponse, SearchVulnerabilitiesError>> SearchVulnerabilitiesAsResult(SearchVulnerabilitiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/vulnerabilities/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SearchVulnerabilitiesResponse>(),
            SearchVulnerabilitiesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
