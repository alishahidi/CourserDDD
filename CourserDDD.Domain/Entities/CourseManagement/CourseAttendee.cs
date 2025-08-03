using CourserDDD.Primitives;
using CourserDDD.ValueObjects;

namespace CourserDDD.Entities;

public class CourseAttendee : BaseEntity
{
    private BaseId _userId;

    private BaseId _courseId;

    internal CourseAttendee(BaseId id, BaseId userId, BaseId courseId) : base(id)
    {
        _userId = userId;
        _courseId = courseId;
    }

    public CourseAttendee(BaseId id) : base(id)
    {
        
    }
}