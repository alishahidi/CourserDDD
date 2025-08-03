using CourserDDD.Primitives;
using CourserDDD.ValueObjects;

namespace CourserDDD.Entities;

public class Instructor : BaseEntity
{
    private FullName _fullName;
    private Bio _bio;
    private LinkedList<Course> _courses;

    internal Instructor(BaseId id, FullName fullName, Bio bio, LinkedList<Course> courses) : base(id)
    {
        _fullName = fullName;
        _bio = bio;
        _courses = courses;
    }
    
    public Instructor(BaseId id) : base(id)
    {
        
    }
}