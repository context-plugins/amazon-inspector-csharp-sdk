using AmazonInspector.Core;
using AmazonInspector.Core.Authentication;
using AmazonInspector.Core.Authentication.ApiKey;

namespace AmazonInspector;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonInspectorClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_INSPECTOR_SIGV4"));
    }
}
