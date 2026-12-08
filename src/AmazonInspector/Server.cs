using AmazonInspector.Core.Models;
using AmazonInspector.Servers;

namespace AmazonInspector;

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
    internal UrlTemplate DefaultInspector2AssessmentRunApi(string path) =>
        _options.DefaultInspector2AssessmentRunApi.Resolve(_environment, path);
    internal UrlTemplate Tertiary(string path) => _options.Tertiary.Resolve(_environment, path);
}
