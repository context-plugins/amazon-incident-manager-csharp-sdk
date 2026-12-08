using AmazonIncidentManager.Servers;

namespace AmazonIncidentManager;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApiOptions DefaultAwsSystemsManagerIncidentManagerCreateReplicationSetApi { get; set; } = new();
}
