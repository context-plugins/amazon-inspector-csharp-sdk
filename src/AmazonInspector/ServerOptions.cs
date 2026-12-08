using AmazonInspector.Servers;

namespace AmazonInspector;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultInspector2AssessmentRunApiOptions DefaultInspector2AssessmentRunApi { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
}
