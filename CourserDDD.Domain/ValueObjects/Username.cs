using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record Username
{
    public string Value { get; }

    public Username(String value)
    {
        if (String.IsNullOrWhiteSpace(Value))
        {
            throw new UsernameIsNullOrEmptyException();
        }

        Value = value;
    }
    
    public static implicit operator String(Username value) => value.Value;
    public static implicit operator Username(String value) => new(value);

}