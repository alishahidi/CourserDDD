using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record Price
{
    public decimal Value { get; }

    public Price(decimal value)
    {
        if (Value < 0)
        {
            throw new PriceInvalidException();
        }
        
        Value = value;
    }
    
    public static implicit operator decimal(Price value) => value.Value;
    public static implicit operator Price(decimal value) => new(value);

}