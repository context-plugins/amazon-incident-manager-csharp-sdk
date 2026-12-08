using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonIncidentManager.Core;
using AmazonIncidentManager.Core.Exceptions;
using AmazonIncidentManager.Core.Models;
using AmazonIncidentManager.Core.Request;
using AmazonIncidentManager.Core.Response;
using AmazonIncidentManager.Errors;
using AmazonIncidentManager.Requests.UpdateReplicationSet;

namespace AmazonIncidentManager.Api;

public sealed class UpdateReplicationSet
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal UpdateReplicationSet(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Update Replication Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateReplicationSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add or delete Regions from your replication set.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateReplicationSetInvoke(UpdateReplicationSetOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi("/updateReplicationSet"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateReplicationSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
