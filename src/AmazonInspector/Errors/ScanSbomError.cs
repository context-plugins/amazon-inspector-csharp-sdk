using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonInspector.Core.ErrorResponse;
using AmazonInspector.Core.Models;
using AmazonInspector.Models;

namespace AmazonInspector.Errors;

public sealed class ScanSbomError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InspectorScanInternalServerException> _inspectorScanInternalServerExceptionValue;

    private readonly Optional<InspectorScanValidationException> _inspectorScanValidationExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private ScanSbomError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InspectorScanInternalServerException> inspectorScanInternalServerExceptionValue,
        Optional<InspectorScanValidationException> inspectorScanValidationExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _inspectorScanInternalServerExceptionValue = inspectorScanInternalServerExceptionValue;
        _inspectorScanValidationExceptionValue = inspectorScanValidationExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static ScanSbomError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default);

    private static ScanSbomError AsInspectorScanInternalServerException(InspectorScanInternalServerException value) =>
        new(default, Optional<InspectorScanInternalServerException>.Some(value), default, default, default);

    private static ScanSbomError AsInspectorScanValidationException(InspectorScanValidationException value) =>
        new(default, default, Optional<InspectorScanValidationException>.Some(value), default, default);

    private static ScanSbomError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static ScanSbomError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInspectorScanInternalServerException([NotNullWhen(true)] out InspectorScanInternalServerException? value) =>
        _inspectorScanInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetInspectorScanValidationException([NotNullWhen(true)] out InspectorScanValidationException? value) =>
        _inspectorScanValidationExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InspectorScanInternalServerException, TResult> onInspectorScanInternalServerException,
        Func<InspectorScanValidationException, TResult> onInspectorScanValidationException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInspectorScanInternalServerException(
                out var inspectorScanInternalServerExceptionValue) => onInspectorScanInternalServerException(
                inspectorScanInternalServerExceptionValue),
            _ when TryGetInspectorScanValidationException(
                out var inspectorScanValidationExceptionValue) => onInspectorScanValidationException(
                inspectorScanValidationExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ScanSbomError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InspectorScanInternalServerException> onInspectorScanInternalServerException,
        Action<InspectorScanValidationException> onInspectorScanValidationException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInspectorScanInternalServerException(
            out var inspectorScanInternalServerExceptionValue)) onInspectorScanInternalServerException(
            inspectorScanInternalServerExceptionValue);
        else if (TryGetInspectorScanValidationException(
            out var inspectorScanValidationExceptionValue)) onInspectorScanValidationException(
            inspectorScanValidationExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ScanSbomError)} holds no value.");
    }

    private static Task<ScanSbomError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InspectorScanValidationException>().As(AsInspectorScanValidationException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InspectorScanInternalServerException>().As(AsInspectorScanInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ScanSbomError> Response { get; } = new(Create);
}
