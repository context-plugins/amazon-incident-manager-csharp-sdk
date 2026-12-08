using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonIncidentManager.Core;
using AmazonIncidentManager.Core.Exceptions;
using AmazonIncidentManager.Core.Models;
using AmazonIncidentManager.Core.Request;
using AmazonIncidentManager.Core.Response;
using AmazonIncidentManager.Errors;
using AmazonIncidentManager.Models;
using AmazonIncidentManager.Requests.Getresourcepolicies;

namespace AmazonIncidentManager.Api;

public sealed class Getresourcepolicies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Getresourcepolicies(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Resource Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResourcePoliciesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResourcePoliciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the resource policies attached to the specified response plan.
    /// </remarks>
    public Task<GetResourcePoliciesOutput> GetResourcePolicies(GetResourcePoliciesOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi("/getResourcePolicies"),
            [],
            [new Param("resourceArn", request.ResourceArn)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<GetResourcePoliciesOutput>(),
            GetResourcePoliciesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
