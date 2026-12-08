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
using AmazonIncidentManager.Requests.Getincidentrecord;

namespace AmazonIncidentManager.Api;

public sealed class Getincidentrecord
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Getincidentrecord(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Incident Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIncidentRecordOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIncidentRecordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the details for the specified incident record.
    /// </remarks>
    public Task<GetIncidentRecordOutput> GetIncidentRecord(GetIncidentRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi("/getIncidentRecord"),
            [],
            [new Param("arn", request.Arn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIncidentRecordOutput>(),
            GetIncidentRecordError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
