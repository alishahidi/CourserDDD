using CourserDDD.Primitives;
using CourserDDD.ValueObjects;

namespace CourserDDD.Entities;

public class Invoice : BaseEntity
{
    private Amount _amount;
    private DateTime _date;
    private BaseId _userId;
    private BaseId _courseId;

    public Invoice(BaseId id) : base(id)
    {
        
    }

    internal Invoice(BaseId id, Amount amount, DateTime date, BaseId courseId) : base(id)
    {
        _amount = amount;
        _date = date;
        _courseId = courseId;
    }
}