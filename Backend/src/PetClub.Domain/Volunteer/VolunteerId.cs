namespace PetClub.Domain.Volunteer;

public record VolunteerId : IComparable<VolunteerId>
{
    //private IComparable<VolunteerId> _comparableImplementation;

    private VolunteerId(Guid value)
    {
        Value = value;
    }

    public Guid Value { get; }

    public static VolunteerId NewVolunteerId() => new(Guid.NewGuid());
    public static VolunteerId Empty() => new(Guid.Empty);
    public static VolunteerId Create(Guid value) => new(value);
    
    public int CompareTo(VolunteerId? other)
    {
        if (other is null || other.Value == Guid.Empty)
            return 1;
        return Value.CompareTo(other.Value);
    
    }
}