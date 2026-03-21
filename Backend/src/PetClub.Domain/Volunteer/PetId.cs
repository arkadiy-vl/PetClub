namespace PetClub.Domain.Volunteer;

public record PetId : IComparable<PetId>
{
    private PetId(Guid value)
    {
        Value = value;        
    }
    
    public Guid Value { get; }

    public static PetId NewPetId() => new(Guid.NewGuid());
    public static PetId Empty() => new(Guid.Empty);
    public static PetId Create(Guid value) => new(value);


    public int CompareTo(PetId? other)
    {
        if (other is null || other.Value == Guid.Empty)
            return 1;
        return Value.CompareTo(other.Value);
    }
}