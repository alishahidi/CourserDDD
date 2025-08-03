using System.Text.RegularExpressions;
using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record Password
{
    public string Value { get; }

    public Password(String value)
    {
        if (String.IsNullOrWhiteSpace(Value))
        {
            throw new PasswordIsNullOrEmptyException();
        }

        if (Regex.IsMatch(Value, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d])[A-Za-z\d\W]{8,}$"))
        {
            throw new PasswordInvalidException();
        }
        
        Value = value;
    }
    
    public static implicit operator String(Password value) => value.Value;
    public static implicit operator Password(String value) => new(value);

}