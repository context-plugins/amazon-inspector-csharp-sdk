using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// Code that indicates the type of error that is generated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCodeInvalidassessmenttargetarn>))]
public sealed class ErrorCodeInvalidassessmenttargetarn : OpenStringEnum<ErrorCodeInvalidassessmenttargetarn>
{
    private ErrorCodeInvalidassessmenttargetarn(string value) : base(value)
    {
    }

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentTargetArn = new(
        "INVALID_ASSESSMENT_TARGET_ARN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentTemplateArn = new(
        "INVALID_ASSESSMENT_TEMPLATE_ARN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentRunArn = new(
        "INVALID_ASSESSMENT_RUN_ARN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidFindingArn = new("INVALID_FINDING_ARN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidResourceGroupArn = new(
        "INVALID_RESOURCE_GROUP_ARN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidRulesPackageArn = new(
        "INVALID_RULES_PACKAGE_ARN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidResourceArn = new("INVALID_RESOURCE_ARN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidSnsTopicArn = new("INVALID_SNS_TOPIC_ARN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidIamRoleArn = new("INVALID_IAM_ROLE_ARN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentTargetName = new(
        "INVALID_ASSESSMENT_TARGET_NAME");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentTargetNamePattern = new(
        "INVALID_ASSESSMENT_TARGET_NAME_PATTERN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentTemplateName = new(
        "INVALID_ASSESSMENT_TEMPLATE_NAME");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentTemplateNamePattern = new(
        "INVALID_ASSESSMENT_TEMPLATE_NAME_PATTERN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentTemplateDuration = new(
        "INVALID_ASSESSMENT_TEMPLATE_DURATION");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentTemplateDurationRange = new(
        "INVALID_ASSESSMENT_TEMPLATE_DURATION_RANGE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentRunDurationRange = new(
        "INVALID_ASSESSMENT_RUN_DURATION_RANGE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentRunStartTimeRange = new(
        "INVALID_ASSESSMENT_RUN_START_TIME_RANGE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentRunCompletionTimeRange = new(
        "INVALID_ASSESSMENT_RUN_COMPLETION_TIME_RANGE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentRunStateChangeTimeRange = new(
        "INVALID_ASSESSMENT_RUN_STATE_CHANGE_TIME_RANGE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAssessmentRunState = new(
        "INVALID_ASSESSMENT_RUN_STATE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidTag = new("INVALID_TAG");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidTagKey = new("INVALID_TAG_KEY");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidTagValue = new("INVALID_TAG_VALUE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidResourceGroupTagKey = new(
        "INVALID_RESOURCE_GROUP_TAG_KEY");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidResourceGroupTagValue = new(
        "INVALID_RESOURCE_GROUP_TAG_VALUE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAttribute = new("INVALID_ATTRIBUTE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidUserAttribute = new("INVALID_USER_ATTRIBUTE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidUserAttributeKey = new(
        "INVALID_USER_ATTRIBUTE_KEY");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidUserAttributeValue = new(
        "INVALID_USER_ATTRIBUTE_VALUE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidPaginationToken = new("INVALID_PAGINATION_TOKEN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidMaxResults = new("INVALID_MAX_RESULTS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAgentId = new("INVALID_AGENT_ID");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidAutoScalingGroup = new(
        "INVALID_AUTO_SCALING_GROUP");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidRuleName = new("INVALID_RULE_NAME");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidSeverity = new("INVALID_SEVERITY");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidLocale = new("INVALID_LOCALE");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidEvent = new("INVALID_EVENT");

    public static readonly ErrorCodeInvalidassessmenttargetarn AssessmentTargetNameAlreadyTaken = new(
        "ASSESSMENT_TARGET_NAME_ALREADY_TAKEN");

    public static readonly ErrorCodeInvalidassessmenttargetarn AssessmentTemplateNameAlreadyTaken = new(
        "ASSESSMENT_TEMPLATE_NAME_ALREADY_TAKEN");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfAssessmentTargetArns = new(
        "INVALID_NUMBER_OF_ASSESSMENT_TARGET_ARNS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfAssessmentTemplateArns = new(
        "INVALID_NUMBER_OF_ASSESSMENT_TEMPLATE_ARNS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfAssessmentRunArns = new(
        "INVALID_NUMBER_OF_ASSESSMENT_RUN_ARNS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfFindingArns = new(
        "INVALID_NUMBER_OF_FINDING_ARNS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfResourceGroupArns = new(
        "INVALID_NUMBER_OF_RESOURCE_GROUP_ARNS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfRulesPackageArns = new(
        "INVALID_NUMBER_OF_RULES_PACKAGE_ARNS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfAssessmentRunStates = new(
        "INVALID_NUMBER_OF_ASSESSMENT_RUN_STATES");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfTags = new("INVALID_NUMBER_OF_TAGS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfResourceGroupTags = new(
        "INVALID_NUMBER_OF_RESOURCE_GROUP_TAGS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfAttributes = new(
        "INVALID_NUMBER_OF_ATTRIBUTES");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfUserAttributes = new(
        "INVALID_NUMBER_OF_USER_ATTRIBUTES");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfAgentIds = new(
        "INVALID_NUMBER_OF_AGENT_IDS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfAutoScalingGroups = new(
        "INVALID_NUMBER_OF_AUTO_SCALING_GROUPS");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfRuleNames = new(
        "INVALID_NUMBER_OF_RULE_NAMES");

    public static readonly ErrorCodeInvalidassessmenttargetarn InvalidNumberOfSeverities = new(
        "INVALID_NUMBER_OF_SEVERITIES");

    public TResult Match<TResult>(Func<TResult> onInvalidAssessmentTargetArn,
        Func<TResult> onInvalidAssessmentTemplateArn,
        Func<TResult> onInvalidAssessmentRunArn,
        Func<TResult> onInvalidFindingArn,
        Func<TResult> onInvalidResourceGroupArn,
        Func<TResult> onInvalidRulesPackageArn,
        Func<TResult> onInvalidResourceArn,
        Func<TResult> onInvalidSnsTopicArn,
        Func<TResult> onInvalidIamRoleArn,
        Func<TResult> onInvalidAssessmentTargetName,
        Func<TResult> onInvalidAssessmentTargetNamePattern,
        Func<TResult> onInvalidAssessmentTemplateName,
        Func<TResult> onInvalidAssessmentTemplateNamePattern,
        Func<TResult> onInvalidAssessmentTemplateDuration,
        Func<TResult> onInvalidAssessmentTemplateDurationRange,
        Func<TResult> onInvalidAssessmentRunDurationRange,
        Func<TResult> onInvalidAssessmentRunStartTimeRange,
        Func<TResult> onInvalidAssessmentRunCompletionTimeRange,
        Func<TResult> onInvalidAssessmentRunStateChangeTimeRange,
        Func<TResult> onInvalidAssessmentRunState,
        Func<TResult> onInvalidTag,
        Func<TResult> onInvalidTagKey,
        Func<TResult> onInvalidTagValue,
        Func<TResult> onInvalidResourceGroupTagKey,
        Func<TResult> onInvalidResourceGroupTagValue,
        Func<TResult> onInvalidAttribute,
        Func<TResult> onInvalidUserAttribute,
        Func<TResult> onInvalidUserAttributeKey,
        Func<TResult> onInvalidUserAttributeValue,
        Func<TResult> onInvalidPaginationToken,
        Func<TResult> onInvalidMaxResults,
        Func<TResult> onInvalidAgentId,
        Func<TResult> onInvalidAutoScalingGroup,
        Func<TResult> onInvalidRuleName,
        Func<TResult> onInvalidSeverity,
        Func<TResult> onInvalidLocale,
        Func<TResult> onInvalidEvent,
        Func<TResult> onAssessmentTargetNameAlreadyTaken,
        Func<TResult> onAssessmentTemplateNameAlreadyTaken,
        Func<TResult> onInvalidNumberOfAssessmentTargetArns,
        Func<TResult> onInvalidNumberOfAssessmentTemplateArns,
        Func<TResult> onInvalidNumberOfAssessmentRunArns,
        Func<TResult> onInvalidNumberOfFindingArns,
        Func<TResult> onInvalidNumberOfResourceGroupArns,
        Func<TResult> onInvalidNumberOfRulesPackageArns,
        Func<TResult> onInvalidNumberOfAssessmentRunStates,
        Func<TResult> onInvalidNumberOfTags,
        Func<TResult> onInvalidNumberOfResourceGroupTags,
        Func<TResult> onInvalidNumberOfAttributes,
        Func<TResult> onInvalidNumberOfUserAttributes,
        Func<TResult> onInvalidNumberOfAgentIds,
        Func<TResult> onInvalidNumberOfAutoScalingGroups,
        Func<TResult> onInvalidNumberOfRuleNames,
        Func<TResult> onInvalidNumberOfSeverities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidAssessmentTargetArn => onInvalidAssessmentTargetArn(),
            _ when this == InvalidAssessmentTemplateArn => onInvalidAssessmentTemplateArn(),
            _ when this == InvalidAssessmentRunArn => onInvalidAssessmentRunArn(),
            _ when this == InvalidFindingArn => onInvalidFindingArn(),
            _ when this == InvalidResourceGroupArn => onInvalidResourceGroupArn(),
            _ when this == InvalidRulesPackageArn => onInvalidRulesPackageArn(),
            _ when this == InvalidResourceArn => onInvalidResourceArn(),
            _ when this == InvalidSnsTopicArn => onInvalidSnsTopicArn(),
            _ when this == InvalidIamRoleArn => onInvalidIamRoleArn(),
            _ when this == InvalidAssessmentTargetName => onInvalidAssessmentTargetName(),
            _ when this == InvalidAssessmentTargetNamePattern => onInvalidAssessmentTargetNamePattern(),
            _ when this == InvalidAssessmentTemplateName => onInvalidAssessmentTemplateName(),
            _ when this == InvalidAssessmentTemplateNamePattern => onInvalidAssessmentTemplateNamePattern(),
            _ when this == InvalidAssessmentTemplateDuration => onInvalidAssessmentTemplateDuration(),
            _ when this == InvalidAssessmentTemplateDurationRange => onInvalidAssessmentTemplateDurationRange(),
            _ when this == InvalidAssessmentRunDurationRange => onInvalidAssessmentRunDurationRange(),
            _ when this == InvalidAssessmentRunStartTimeRange => onInvalidAssessmentRunStartTimeRange(),
            _ when this == InvalidAssessmentRunCompletionTimeRange => onInvalidAssessmentRunCompletionTimeRange(),
            _ when this == InvalidAssessmentRunStateChangeTimeRange => onInvalidAssessmentRunStateChangeTimeRange(),
            _ when this == InvalidAssessmentRunState => onInvalidAssessmentRunState(),
            _ when this == InvalidTag => onInvalidTag(),
            _ when this == InvalidTagKey => onInvalidTagKey(),
            _ when this == InvalidTagValue => onInvalidTagValue(),
            _ when this == InvalidResourceGroupTagKey => onInvalidResourceGroupTagKey(),
            _ when this == InvalidResourceGroupTagValue => onInvalidResourceGroupTagValue(),
            _ when this == InvalidAttribute => onInvalidAttribute(),
            _ when this == InvalidUserAttribute => onInvalidUserAttribute(),
            _ when this == InvalidUserAttributeKey => onInvalidUserAttributeKey(),
            _ when this == InvalidUserAttributeValue => onInvalidUserAttributeValue(),
            _ when this == InvalidPaginationToken => onInvalidPaginationToken(),
            _ when this == InvalidMaxResults => onInvalidMaxResults(),
            _ when this == InvalidAgentId => onInvalidAgentId(),
            _ when this == InvalidAutoScalingGroup => onInvalidAutoScalingGroup(),
            _ when this == InvalidRuleName => onInvalidRuleName(),
            _ when this == InvalidSeverity => onInvalidSeverity(),
            _ when this == InvalidLocale => onInvalidLocale(),
            _ when this == InvalidEvent => onInvalidEvent(),
            _ when this == AssessmentTargetNameAlreadyTaken => onAssessmentTargetNameAlreadyTaken(),
            _ when this == AssessmentTemplateNameAlreadyTaken => onAssessmentTemplateNameAlreadyTaken(),
            _ when this == InvalidNumberOfAssessmentTargetArns => onInvalidNumberOfAssessmentTargetArns(),
            _ when this == InvalidNumberOfAssessmentTemplateArns => onInvalidNumberOfAssessmentTemplateArns(),
            _ when this == InvalidNumberOfAssessmentRunArns => onInvalidNumberOfAssessmentRunArns(),
            _ when this == InvalidNumberOfFindingArns => onInvalidNumberOfFindingArns(),
            _ when this == InvalidNumberOfResourceGroupArns => onInvalidNumberOfResourceGroupArns(),
            _ when this == InvalidNumberOfRulesPackageArns => onInvalidNumberOfRulesPackageArns(),
            _ when this == InvalidNumberOfAssessmentRunStates => onInvalidNumberOfAssessmentRunStates(),
            _ when this == InvalidNumberOfTags => onInvalidNumberOfTags(),
            _ when this == InvalidNumberOfResourceGroupTags => onInvalidNumberOfResourceGroupTags(),
            _ when this == InvalidNumberOfAttributes => onInvalidNumberOfAttributes(),
            _ when this == InvalidNumberOfUserAttributes => onInvalidNumberOfUserAttributes(),
            _ when this == InvalidNumberOfAgentIds => onInvalidNumberOfAgentIds(),
            _ when this == InvalidNumberOfAutoScalingGroups => onInvalidNumberOfAutoScalingGroups(),
            _ when this == InvalidNumberOfRuleNames => onInvalidNumberOfRuleNames(),
            _ when this == InvalidNumberOfSeverities => onInvalidNumberOfSeverities(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidAssessmentTargetArn,
        Action onInvalidAssessmentTemplateArn,
        Action onInvalidAssessmentRunArn,
        Action onInvalidFindingArn,
        Action onInvalidResourceGroupArn,
        Action onInvalidRulesPackageArn,
        Action onInvalidResourceArn,
        Action onInvalidSnsTopicArn,
        Action onInvalidIamRoleArn,
        Action onInvalidAssessmentTargetName,
        Action onInvalidAssessmentTargetNamePattern,
        Action onInvalidAssessmentTemplateName,
        Action onInvalidAssessmentTemplateNamePattern,
        Action onInvalidAssessmentTemplateDuration,
        Action onInvalidAssessmentTemplateDurationRange,
        Action onInvalidAssessmentRunDurationRange,
        Action onInvalidAssessmentRunStartTimeRange,
        Action onInvalidAssessmentRunCompletionTimeRange,
        Action onInvalidAssessmentRunStateChangeTimeRange,
        Action onInvalidAssessmentRunState,
        Action onInvalidTag,
        Action onInvalidTagKey,
        Action onInvalidTagValue,
        Action onInvalidResourceGroupTagKey,
        Action onInvalidResourceGroupTagValue,
        Action onInvalidAttribute,
        Action onInvalidUserAttribute,
        Action onInvalidUserAttributeKey,
        Action onInvalidUserAttributeValue,
        Action onInvalidPaginationToken,
        Action onInvalidMaxResults,
        Action onInvalidAgentId,
        Action onInvalidAutoScalingGroup,
        Action onInvalidRuleName,
        Action onInvalidSeverity,
        Action onInvalidLocale,
        Action onInvalidEvent,
        Action onAssessmentTargetNameAlreadyTaken,
        Action onAssessmentTemplateNameAlreadyTaken,
        Action onInvalidNumberOfAssessmentTargetArns,
        Action onInvalidNumberOfAssessmentTemplateArns,
        Action onInvalidNumberOfAssessmentRunArns,
        Action onInvalidNumberOfFindingArns,
        Action onInvalidNumberOfResourceGroupArns,
        Action onInvalidNumberOfRulesPackageArns,
        Action onInvalidNumberOfAssessmentRunStates,
        Action onInvalidNumberOfTags,
        Action onInvalidNumberOfResourceGroupTags,
        Action onInvalidNumberOfAttributes,
        Action onInvalidNumberOfUserAttributes,
        Action onInvalidNumberOfAgentIds,
        Action onInvalidNumberOfAutoScalingGroups,
        Action onInvalidNumberOfRuleNames,
        Action onInvalidNumberOfSeverities,
        Action<string> otherwise)
    {
        if (this == InvalidAssessmentTargetArn) onInvalidAssessmentTargetArn();
        else if (this == InvalidAssessmentTemplateArn) onInvalidAssessmentTemplateArn();
        else if (this == InvalidAssessmentRunArn) onInvalidAssessmentRunArn();
        else if (this == InvalidFindingArn) onInvalidFindingArn();
        else if (this == InvalidResourceGroupArn) onInvalidResourceGroupArn();
        else if (this == InvalidRulesPackageArn) onInvalidRulesPackageArn();
        else if (this == InvalidResourceArn) onInvalidResourceArn();
        else if (this == InvalidSnsTopicArn) onInvalidSnsTopicArn();
        else if (this == InvalidIamRoleArn) onInvalidIamRoleArn();
        else if (this == InvalidAssessmentTargetName) onInvalidAssessmentTargetName();
        else if (this == InvalidAssessmentTargetNamePattern) onInvalidAssessmentTargetNamePattern();
        else if (this == InvalidAssessmentTemplateName) onInvalidAssessmentTemplateName();
        else if (this == InvalidAssessmentTemplateNamePattern) onInvalidAssessmentTemplateNamePattern();
        else if (this == InvalidAssessmentTemplateDuration) onInvalidAssessmentTemplateDuration();
        else if (this == InvalidAssessmentTemplateDurationRange) onInvalidAssessmentTemplateDurationRange();
        else if (this == InvalidAssessmentRunDurationRange) onInvalidAssessmentRunDurationRange();
        else if (this == InvalidAssessmentRunStartTimeRange) onInvalidAssessmentRunStartTimeRange();
        else if (this == InvalidAssessmentRunCompletionTimeRange) onInvalidAssessmentRunCompletionTimeRange();
        else if (this == InvalidAssessmentRunStateChangeTimeRange) onInvalidAssessmentRunStateChangeTimeRange();
        else if (this == InvalidAssessmentRunState) onInvalidAssessmentRunState();
        else if (this == InvalidTag) onInvalidTag();
        else if (this == InvalidTagKey) onInvalidTagKey();
        else if (this == InvalidTagValue) onInvalidTagValue();
        else if (this == InvalidResourceGroupTagKey) onInvalidResourceGroupTagKey();
        else if (this == InvalidResourceGroupTagValue) onInvalidResourceGroupTagValue();
        else if (this == InvalidAttribute) onInvalidAttribute();
        else if (this == InvalidUserAttribute) onInvalidUserAttribute();
        else if (this == InvalidUserAttributeKey) onInvalidUserAttributeKey();
        else if (this == InvalidUserAttributeValue) onInvalidUserAttributeValue();
        else if (this == InvalidPaginationToken) onInvalidPaginationToken();
        else if (this == InvalidMaxResults) onInvalidMaxResults();
        else if (this == InvalidAgentId) onInvalidAgentId();
        else if (this == InvalidAutoScalingGroup) onInvalidAutoScalingGroup();
        else if (this == InvalidRuleName) onInvalidRuleName();
        else if (this == InvalidSeverity) onInvalidSeverity();
        else if (this == InvalidLocale) onInvalidLocale();
        else if (this == InvalidEvent) onInvalidEvent();
        else if (this == AssessmentTargetNameAlreadyTaken) onAssessmentTargetNameAlreadyTaken();
        else if (this == AssessmentTemplateNameAlreadyTaken) onAssessmentTemplateNameAlreadyTaken();
        else if (this == InvalidNumberOfAssessmentTargetArns) onInvalidNumberOfAssessmentTargetArns();
        else if (this == InvalidNumberOfAssessmentTemplateArns) onInvalidNumberOfAssessmentTemplateArns();
        else if (this == InvalidNumberOfAssessmentRunArns) onInvalidNumberOfAssessmentRunArns();
        else if (this == InvalidNumberOfFindingArns) onInvalidNumberOfFindingArns();
        else if (this == InvalidNumberOfResourceGroupArns) onInvalidNumberOfResourceGroupArns();
        else if (this == InvalidNumberOfRulesPackageArns) onInvalidNumberOfRulesPackageArns();
        else if (this == InvalidNumberOfAssessmentRunStates) onInvalidNumberOfAssessmentRunStates();
        else if (this == InvalidNumberOfTags) onInvalidNumberOfTags();
        else if (this == InvalidNumberOfResourceGroupTags) onInvalidNumberOfResourceGroupTags();
        else if (this == InvalidNumberOfAttributes) onInvalidNumberOfAttributes();
        else if (this == InvalidNumberOfUserAttributes) onInvalidNumberOfUserAttributes();
        else if (this == InvalidNumberOfAgentIds) onInvalidNumberOfAgentIds();
        else if (this == InvalidNumberOfAutoScalingGroups) onInvalidNumberOfAutoScalingGroups();
        else if (this == InvalidNumberOfRuleNames) onInvalidNumberOfRuleNames();
        else if (this == InvalidNumberOfSeverities) onInvalidNumberOfSeverities();
        else otherwise(Value);
    }
}
