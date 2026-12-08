using System.Net.Http;

namespace AmazonIncidentManager.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
