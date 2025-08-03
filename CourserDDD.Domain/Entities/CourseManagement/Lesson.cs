using CourserDDD.Primitives;
using CourserDDD.ValueObjects;

namespace CourserDDD.Entities;

public class Lesson : BaseEntity
{
    private VideoUrl _videoUrl;
    private BaseId _courseCatalogId;

    internal Lesson(BaseId id, VideoUrl videoUrl, BaseId courseCatalogId) : base(id)
    {
        _videoUrl = videoUrl;
        _courseCatalogId = courseCatalogId;
    }
    
    public Lesson(BaseId id) : base(id)
    {
        
    }
    
}