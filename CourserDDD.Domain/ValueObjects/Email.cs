using System.Net.Mail;
using CourserDDD.Exceptions;

namespace CourserDDD.ValueObjects;

public record Email
{
    public string Value { get; }

    public Email(String value)
    {
        if (String.IsNullOrWhiteSpace(Value))
        {
            throw new EmailIsNullOrEmptyException();
        }

        try
        {
            new MailAddress(Value);
        }
        catch
        {
            throw new EmailInvalidException();
        }
        
        Value = value;
    }
    
    public static implicit operator String(Email value) => value.Value;
    public static implicit operator Email(String value) => new(value);

}