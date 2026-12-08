using System.Net.Http;
using AmazonInspector.Api;
using AmazonInspector.Core;
using AmazonInspector.Core.Configuration;
using AmazonInspector.Core.Logging;
using AmazonInspector.Core.Models;

namespace AmazonInspector;

/// <summary>
/// Generated from AWS's published Smithy model for Inspector2. 1 operation(s).
/// </summary>
public sealed class AmazonInspectorClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonInspectorClient(HttpClient httpClient, AmazonInspectorClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonInspectorClient/2020-06-08 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2020-06-08"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_INSPECTOR_LOG"),
            "AmazonInspectorClient",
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

    public Accountpermissions Accountpermissions => field ??= new Accountpermissions(_rawClient, _server, _auth);

    public AssessmentRunApi AssessmentRunApi => field ??= new AssessmentRunApi(_rawClient, _server, _auth);

    public AssessmentTargetApi AssessmentTargetApi => field ??= new AssessmentTargetApi(_rawClient, _server, _auth);

    public AssessmentTemplateApi AssessmentTemplateApi =>
        field ??= new AssessmentTemplateApi(_rawClient, _server, _auth);

    public Cis Cis => field ??= new Cis(_rawClient, _server, _auth);

    public Cissession Cissession => field ??= new Cissession(_rawClient, _server, _auth);

    public Codesecurity Codesecurity => field ??= new Codesecurity(_rawClient, _server, _auth);

    public Codesnippet Codesnippet => field ??= new Codesnippet(_rawClient, _server, _auth);

    public ConfigurationApi ConfigurationApi => field ??= new ConfigurationApi(_rawClient, _server, _auth);

    public ConnectorApi ConnectorApi => field ??= new ConnectorApi(_rawClient, _server, _auth);

    public Coverage Coverage => field ??= new Coverage(_rawClient, _server, _auth);

    public Delegatedadminaccounts Delegatedadminaccounts =>
        field ??= new Delegatedadminaccounts(_rawClient, _server, _auth);

    public Disable Disable => field ??= new Disable(_rawClient, _server, _auth);

    public Ec2Deepinspectionconfiguration Ec2Deepinspectionconfiguration =>
        field ??= new Ec2Deepinspectionconfiguration(_rawClient, _server, _auth);

    public Ec2Deepinspectionstatus Ec2Deepinspectionstatus =>
        field ??= new Ec2Deepinspectionstatus(_rawClient, _server, _auth);

    public Enable Enable => field ??= new Enable(_rawClient, _server, _auth);

    public Encryptionkey Encryptionkey => field ??= new Encryptionkey(_rawClient, _server, _auth);

    public Filters Filters => field ??= new Filters(_rawClient, _server, _auth);

    public Findings Findings => field ??= new Findings(_rawClient, _server, _auth);

    public FreetrialinfoApi FreetrialinfoApi => field ??= new FreetrialinfoApi(_rawClient, _server, _auth);

    public Members Members => field ??= new Members(_rawClient, _server, _auth);

    public Ondemand Ondemand => field ??= new Ondemand(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public OrganizationConfiguration OrganizationConfiguration =>
        field ??= new OrganizationConfiguration(_rawClient, _server, _auth);

    public Reporting Reporting => field ??= new Reporting(_rawClient, _server, _auth);

    public Sbomexport Sbomexport => field ??= new Sbomexport(_rawClient, _server, _auth);

    public Scanning Scanning => field ??= new Scanning(_rawClient, _server, _auth);

    public StatusApi StatusApi => field ??= new StatusApi(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public UsageApi UsageApi => field ??= new UsageApi(_rawClient, _server, _auth);

    public Vulnerabilities Vulnerabilities => field ??= new Vulnerabilities(_rawClient, _server, _auth);
}
