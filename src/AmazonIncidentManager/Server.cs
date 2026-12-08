using AmazonIncidentManager.Core.Models;
using AmazonIncidentManager.Servers;

namespace AmazonIncidentManager;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi(string path) =>
        _options.DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi.Resolve(_environment, path);
}
