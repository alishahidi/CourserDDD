using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record RoleName
{
    public string Value { get; }

    public RoleName(String value)
    {
        if (String.IsNullOrWhiteSpace(Value))
        {
            throw new RoleNameIsNullOrEmptyException();
        }
        
        Value = value;
    }
    
    public static implicit operator String(RoleName value) => value.Value;
    public static implicit operator RoleName(String value) => new(value);

}