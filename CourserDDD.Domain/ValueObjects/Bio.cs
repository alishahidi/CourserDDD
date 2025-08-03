using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record Bio
{
    public string Value { get; }

    public Bio(String value)
    {
        if (String.IsNullOrWhiteSpace(Value))
        {
            throw new BioIsNullOrEmptyException();
        }

        if (Value.Length > 120)
        {
            throw new BioInvalidLengthException();
        }
        
        Value = value;
    }
    
    public static implicit operator String(Bio value) => value.Value;
    public static implicit operator Bio(String value) => new(value);

}