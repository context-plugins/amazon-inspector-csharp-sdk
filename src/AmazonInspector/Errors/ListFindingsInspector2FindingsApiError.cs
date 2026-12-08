using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonInspector.Core.ErrorResponse;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Errors;

public sealed class ListFindingsInspector2FindingsApiError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListFindingsInspector2FindingsApiError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListFindingsInspector2FindingsApiError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListFindingsInspector2FindingsApiError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(ListFindingsInspector2FindingsApiError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListFindingsInspector2FindingsApiError)} holds no value.");
    }

    private static Task<ListFindingsInspector2FindingsApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListFindingsInspector2FindingsApiError> Response { get; } = new(Create);
}
