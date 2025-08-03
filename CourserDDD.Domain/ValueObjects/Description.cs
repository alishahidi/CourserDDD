using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record Description
{
    public string Value { get; }

    public Description(String value)
    {
        if (String.IsNullOrWhiteSpace(Value))
        {
            throw new DescriptionIsNullOrEmptyException();
        }

        if (Value.Length > 120)
        {
            throw new DescriptionInvalidLengthException();
        }
        
        Value = value;
    }
    
    public static implicit operator String(Description value) => value.Value;
    public static implicit operator Description(String value) => new(value);

}