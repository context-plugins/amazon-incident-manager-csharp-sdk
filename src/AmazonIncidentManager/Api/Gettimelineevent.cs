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
using AmazonIncidentManager.Requests.Gettimelineevent;

namespace AmazonIncidentManager.Api;

public sealed class Gettimelineevent
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Gettimelineevent(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Timeline Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetTimelineEventOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTimelineEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a timeline event based on its ID and incident record.
    /// </remarks>
    public Task<GetTimelineEventOutput> GetTimelineEvent(GetTimelineEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi("/getTimelineEvent"),
            [],
            [new Param("incidentRecordArn", request.IncidentRecordArn), new Param("eventId", request.EventId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetTimelineEventOutput>(),
            GetTimelineEventError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
