using CourserDDD.Primitives;
using CourserDDD.ValueObjects;

namespace CourserDDD.Entities;

public class Course : BaseEntity
{
    private Title _title;
    private Description _description;
    private bool _isFree;
    private Price _price;
    private BaseId _instructorId;
    private LinkedList<CourseAttendee> _courseAttendees;
    private LinkedList<CourseCatalog> _courseCatalogs;

    internal Course(BaseId id, Title title, Description description, bool isFree, Price price, BaseId instructorId,
        LinkedList<CourseAttendee> courseAttendees, LinkedList<CourseCatalog> courseCatalogs) : base(id)
    {
        _title = title;
        _description = description;
        _isFree = isFree;
        _price = price;
        _instructorId = instructorId;
        _courseAttendees = courseAttendees;
        _courseCatalogs = courseCatalogs;
    }
    
    public Course(BaseId id) : base(id)
    {
        
    }
        
    
}