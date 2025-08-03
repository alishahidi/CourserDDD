using CourserDDD.ValueObjects;

namespace CourserDDD.Primitives;

public abstract class BaseEntity(BaseId id)
{
    public BaseId Id { get; private set; } = id;
}