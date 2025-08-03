using CourserDDD.Primitives;
using CourserDDD.ValueObjects;

namespace CourserDDD.Entities;

public class Role : BaseEntity
{
    private RoleName _name;
    private LinkedList<UserRole> _userRoles;

    public Role(BaseId id) : base(id)
    {
        
    }

    internal Role(BaseId id, RoleName name, LinkedList<UserRole> userRoles) : base(id)
    {
        _name = name;
        _userRoles = userRoles;
    }
}