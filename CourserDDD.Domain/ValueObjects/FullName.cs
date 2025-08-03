using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record FullName
{
    public string Value { get; }

    public FullName(String value)
    {
        if (String.IsNullOrWhiteSpace(Value))
        {
            throw new FullNameIsNullOrEmptyException();
        }

        if (Value.Length > 120)
        {
            throw new FullNameInvalidLengthException();
        }
        
        Value = value;
    }
    
    public static implicit operator String(FullName value) => value.Value;
    public static implicit operator FullName(String value) => new(value);

}