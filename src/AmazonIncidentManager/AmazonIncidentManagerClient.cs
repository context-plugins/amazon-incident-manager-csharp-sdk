using System.Net.Http;
using AmazonIncidentManager.Api;
using AmazonIncidentManager.Core;
using AmazonIncidentManager.Core.Configuration;
using AmazonIncidentManager.Core.Logging;
using AmazonIncidentManager.Core.Models;

namespace AmazonIncidentManager;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Systems Manager Incident Manager. 5 operation(s).
/// </summary>
public sealed class AmazonIncidentManagerClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonIncidentManagerClient(HttpClient httpClient, AmazonIncidentManagerClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonIncidentManagerClient/2018-05-10 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-05-10"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_INCIDENT_MANAGER_LOG"),
            "AmazonIncidentManagerClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public ContactApi ContactApi => field ??= new ContactApi(_rawClient, _server, _auth);

    public ContactChannelApi ContactChannelApi => field ??= new ContactChannelApi(_rawClient, _server, _auth);

    public CreateReplicationSet CreateReplicationSet => field ??= new CreateReplicationSet(_rawClient, _server, _auth);

    public CreateResponsePlan CreateResponsePlan => field ??= new CreateResponsePlan(_rawClient, _server, _auth);

    public CreateTimelineEvent CreateTimelineEvent => field ??= new CreateTimelineEvent(_rawClient, _server, _auth);

    public DeleteIncidentRecord DeleteIncidentRecord => field ??= new DeleteIncidentRecord(_rawClient, _server, _auth);

    public DeleteResponsePlan DeleteResponsePlan => field ??= new DeleteResponsePlan(_rawClient, _server, _auth);

    public DeleteTimelineEvent DeleteTimelineEvent => field ??= new DeleteTimelineEvent(_rawClient, _server, _auth);

    public Deletereplicationset Deletereplicationset => field ??= new Deletereplicationset(_rawClient, _server, _auth);

    public Deleteresourcepolicy Deleteresourcepolicy => field ??= new Deleteresourcepolicy(_rawClient, _server, _auth);

    public EngagementApi EngagementApi => field ??= new EngagementApi(_rawClient, _server, _auth);

    public Getincidentrecord Getincidentrecord => field ??= new Getincidentrecord(_rawClient, _server, _auth);

    public Getreplicationset Getreplicationset => field ??= new Getreplicationset(_rawClient, _server, _auth);

    public Getresourcepolicies Getresourcepolicies => field ??= new Getresourcepolicies(_rawClient, _server, _auth);

    public Getresponseplan Getresponseplan => field ??= new Getresponseplan(_rawClient, _server, _auth);

    public Gettimelineevent Gettimelineevent => field ??= new Gettimelineevent(_rawClient, _server, _auth);

    public ListIncidentRecords ListIncidentRecords => field ??= new ListIncidentRecords(_rawClient, _server, _auth);

    public ListRelatedItems ListRelatedItems => field ??= new ListRelatedItems(_rawClient, _server, _auth);

    public ListReplicationSets ListReplicationSets => field ??= new ListReplicationSets(_rawClient, _server, _auth);

    public ListResponsePlans ListResponsePlans => field ??= new ListResponsePlans(_rawClient, _server, _auth);

    public ListTimelineEvents ListTimelineEvents => field ??= new ListTimelineEvents(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PageApi PageApi => field ??= new PageApi(_rawClient, _server, _auth);

    public Putresourcepolicy Putresourcepolicy => field ??= new Putresourcepolicy(_rawClient, _server, _auth);

    public RotationApi RotationApi => field ??= new RotationApi(_rawClient, _server, _auth);

    public RotationOverrideApi RotationOverrideApi => field ??= new RotationOverrideApi(_rawClient, _server, _auth);

    public StartIncident StartIncident => field ??= new StartIncident(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public UpdateDeletionProtection UpdateDeletionProtection =>
        field ??= new UpdateDeletionProtection(_rawClient, _server, _auth);

    public UpdateIncidentRecord UpdateIncidentRecord => field ??= new UpdateIncidentRecord(_rawClient, _server, _auth);

    public UpdateRelatedItems UpdateRelatedItems => field ??= new UpdateRelatedItems(_rawClient, _server, _auth);

    public UpdateReplicationSet UpdateReplicationSet => field ??= new UpdateReplicationSet(_rawClient, _server, _auth);

    public UpdateResponsePlan UpdateResponsePlan => field ??= new UpdateResponsePlan(_rawClient, _server, _auth);

    public UpdateTimelineEvent UpdateTimelineEvent => field ??= new UpdateTimelineEvent(_rawClient, _server, _auth);
}
