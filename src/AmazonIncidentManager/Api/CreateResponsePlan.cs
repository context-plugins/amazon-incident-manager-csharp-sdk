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
using AmazonIncidentManager.Requests.CreateResponsePlan;

namespace AmazonIncidentManager.Api;

public sealed class CreateResponsePlan
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CreateResponsePlan(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Response Plan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateResponsePlanOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateResponsePlanError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a response plan that automates the initial response to incidents. A response plan engages contacts, starts chat channel collaboration, and initiates runbooks at the beginning of an incident.
    /// </remarks>
    public Task<CreateResponsePlanOutput> CreateResponsePlanInvoke(CreateResponsePlanOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi("/createResponsePlan"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateResponsePlanOutput>(),
            CreateResponsePlanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
