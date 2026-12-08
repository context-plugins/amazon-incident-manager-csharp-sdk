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
using AmazonIncidentManager.Requests.Getreplicationset;

namespace AmazonIncidentManager.Api;

public sealed class Getreplicationset
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Getreplicationset(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Replication Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetReplicationSetOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReplicationSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve your Incident Manager replication set.
    /// </remarks>
    public Task<GetReplicationSetOutput> GetReplicationSet(GetReplicationSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi("/getReplicationSet"),
            [],
            [new Param("arn", request.Arn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReplicationSetOutput>(),
            GetReplicationSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
