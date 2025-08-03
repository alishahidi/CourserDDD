using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record Amount
{
    public decimal Value { get; }

    public Amount(decimal value)
    {
        if (Value < 0)
        {
            throw new AmountInvalidException();
        }
        
        Value = value;
    }
    
    public static implicit operator decimal(Amount value) => value.Value;
    public static implicit operator Amount(decimal value) => new(value);

}