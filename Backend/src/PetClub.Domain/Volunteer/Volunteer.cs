using CSharpFunctionalExtensions;

namespace PetClub.Domain.Volunteer;

public class Volunteer : Entity<VolunteerId>
{
    // требование EF Core
    public Volunteer(VolunteerId id) : base(id) {}

    private readonly List<Pet> _pets = [];

    private Volunteer(
        VolunteerId id,
        string name,
        string email,
        string phoneNumber,
        int yearsOfExperience,
        Requisites requisites,
        string? description,
        IEnumerable<SocialNetworks>? socialNetworks)
        : base(id)
    {
        Name = name;
        Email = email;
        PhoneNumber = phoneNumber;
        YearsOfExperience = yearsOfExperience;
        Requisites = requisites;
        Description = description;
        SocialNetworks = socialNetworks?.ToList();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public string Name { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public int YearsOfExperience { get; private set; }
    public Requisites Requisites { get; }
    public string? Description { get; private set; } 
    public List<SocialNetworks>? SocialNetworks { get; }
    public IReadOnlyList<Pet> Pets => _pets;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static Result<Volunteer> Create(
        string name,
        string email,
        string phoneNumber,
        int yearsOfExperience,
        Requisites requisites,
        string? description,
        IEnumerable<SocialNetworks>? socialNetworks
    )
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Volunteer>("Name cannot be empty");

        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure<Volunteer>("Email cannot be empty");

        if (string.IsNullOrWhiteSpace(phoneNumber))
            return Result.Failure<Volunteer>("Phone number cannot be empty");

        if (yearsOfExperience < 0)
            return Result.Failure<Volunteer>("Years of experience cannot be negative");

        if (string.IsNullOrWhiteSpace(requisites.BankName)
            || string.IsNullOrWhiteSpace(requisites.CardNumber)
            || string.IsNullOrWhiteSpace(requisites.AccountNumber))
            return Result.Failure<Volunteer>("Bank name and Card number and Account number cannot be empty");

        return Result.Success(new Volunteer(
            VolunteerId.NewVolunteerId(),
            name,
            email,
            phoneNumber,
            yearsOfExperience,
            requisites,
            description,
            socialNetworks
        ));
    }

    public int GetAdoptedPetsCount()
    {
        return Pets.Count(p => p.AssistanceStatus == AssistanceStatus.Adopted);
    }

    public int GetOwnerSearchPetsCount()
    {
        return Pets.Count(p => p.AssistanceStatus == AssistanceStatus.OwnerSearch);
    }

    public int GetRequiredTherapyPetsCount()
    {
        return Pets.Count(p => p.AssistanceStatus == AssistanceStatus.RequiredTherapy);
    }
}