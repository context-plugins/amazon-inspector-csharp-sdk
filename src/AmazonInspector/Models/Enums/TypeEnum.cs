using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The type of repository provider for the integration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum GitlabSelfManaged = new("GITLAB_SELF_MANAGED");

    public static readonly TypeEnum Github = new("GITHUB");

    public TResult Match<TResult>(Func<TResult> onGitlabSelfManaged,
        Func<TResult> onGithub,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GitlabSelfManaged => onGitlabSelfManaged(),
            _ when this == Github => onGithub(),
            _ => otherwise(Value)
        };

    public void Match(Action onGitlabSelfManaged, Action onGithub, Action<string> otherwise)
    {
        if (this == GitlabSelfManaged) onGitlabSelfManaged();
        else if (this == Github) onGithub();
        else otherwise(Value);
    }
}
