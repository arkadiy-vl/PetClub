namespace PetClub.Domain.Species;

public record BreedId : IComparable<BreedId>
{
    //private IComparable<BreedId> _comparableImplementation;
    private BreedId(Guid value)
    {
        Value = value;        
    }
    
    public Guid Value { get; }

    public static BreedId NewBreedId() => new(Guid.NewGuid());
    public static BreedId Empty() => new(Guid.Empty);
    public static BreedId Create(Guid value) => new(value);
    
    public int CompareTo(BreedId? other)
    {
        if (other is null || other.Value == Guid.Empty)
            return 1;
        return Value.CompareTo(other.Value);
    }
}