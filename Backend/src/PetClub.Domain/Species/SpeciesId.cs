namespace PetClub.Domain.Species;

public record SpeciesId : IComparable<SpeciesId>
{
    //private IComparable<BreedId> _comparableImplementation;
    private SpeciesId(Guid value)
    {
        Value = value;        
    }
    
    public Guid Value { get; }

    public static SpeciesId NewSpeciesId() => new(Guid.NewGuid());
    public static SpeciesId Empty() => new(Guid.Empty);
    public static SpeciesId Create(Guid value) => new(value);
    
    public int CompareTo(SpeciesId? other)
    {
        if (other is null || other.Value == Guid.Empty)
            return 1;
        return Value.CompareTo(other.Value);
    }
}