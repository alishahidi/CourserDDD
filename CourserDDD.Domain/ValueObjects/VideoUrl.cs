using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record VideoUrl
{
    public string Value { get; }

    public VideoUrl(String value)
    {
        if (String.IsNullOrWhiteSpace(Value))
        {
            throw new VideoUrlIsNullOrEmptyException();
        }

        if (!Uri.IsWellFormedUriString(Value, UriKind.Absolute))
        {
            throw new VideoUrlInvalidUriException();
        }

        Value = value;
    }
    
    public static implicit operator String(VideoUrl value) => value.Value;
    public static implicit operator VideoUrl(String value) => new(value);

}