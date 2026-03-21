using CSharpFunctionalExtensions;

namespace PetClub.Domain.Species;

// вид животного
public class Species : Entity<SpeciesId>
{
    private readonly List<Breed> _breeds = [];

    // Требование EF Core
    public Species(SpeciesId id) : base(id) {}

    private Species(SpeciesId id, string name, string? description) : base(id)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; } = null;
    public IReadOnlyList<Breed> Breeds => _breeds;

    public static Result<Species> Create(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Species>("Name can not be empty");

        return Result.Success(
            new Species(
                SpeciesId.NewSpeciesId(),
                name,
                description));
    }
}