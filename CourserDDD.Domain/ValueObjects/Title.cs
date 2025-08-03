using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record Title
{
    public string Value { get; }

    public Title(String value)
    {
        if (String.IsNullOrWhiteSpace(Value))
        {
            throw new TitleIsNullOrEmptyException();
        }

        if (Value.Length > 50)
        {
            throw new TitleInvalidLengthException();
        }
        
        Value = value;
    }
    
    public static implicit operator String(Title value) => value.Value;
    public static implicit operator Title(String value) => new(value);

}