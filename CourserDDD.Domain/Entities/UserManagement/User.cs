using CourserDDD.Primitives;
using CourserDDD.ValueObjects;

namespace CourserDDD.Entities;

public class User : BaseEntity
{
    internal Username _userName;
    internal Password _passwordHash;
    internal Email _email;
    internal bool _isConfirmed;
    internal LinkedList<UserRole> _userRoles;

    public User(BaseId id) : base(id)
    {
    }

    internal User(BaseId id, Username userName, Password passwordHash, Email email, bool isConfirmed,
        LinkedList<UserRole> userRoles) : base(id)
    {
        _userName = userName;
        _passwordHash = passwordHash;
        _email = email;
        _isConfirmed = isConfirmed;
        _userRoles = userRoles;
    }
     
}