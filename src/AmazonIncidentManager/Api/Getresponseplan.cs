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
using AmazonIncidentManager.Requests.Getresponseplan;

namespace AmazonIncidentManager.Api;

public sealed class Getresponseplan
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Getresponseplan(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Response Plan
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetResponsePlanOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResponsePlanError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the details of the specified response plan.
    /// </remarks>
    public Task<GetResponsePlanOutput> GetResponsePlan(GetResponsePlanRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi("/getResponsePlan"),
            [],
            [new Param("arn", request.Arn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetResponsePlanOutput>(),
            GetResponsePlanError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
