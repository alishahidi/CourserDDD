using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record BaseId
{
    public Guid Value { get; }

    public BaseId(Guid id)
    {
        if (Value == Guid.Empty)
        {
            throw new BaseIdNullException();
        }
        
        Value = id;
    }
    
    public static implicit operator Guid(BaseId id) => id.Value;
    public static implicit operator BaseId(Guid id) => new(id);
}