using CSharpFunctionalExtensions;

namespace PetClub.Domain.Species;

// порода животного
public class Breed : Entity<BreedId>
{
    public Breed(BreedId id) : base(id) { }

    private Breed(
        BreedId id,
        string name,
        SpeciesId speciesId) : base(id)
    {
        Name = name;
        SpeciesId = speciesId;
    }

    public string Name { get; set; } = string.Empty;
    public SpeciesId SpeciesId { get; }

    public static Result<Breed> Create(
        string name,
        SpeciesId speciesId)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Breed>("Name cannot be empty");
        
        if(speciesId == null || speciesId.Value == Guid.Empty)
            return Result.Failure<Breed>("SpeciesId cannot be empty");

        return Result.Success(
            new Breed(
                BreedId.NewBreedId(),
                name, 
                speciesId));
    }
}
