using CSharpFunctionalExtensions;
using PetClub.Domain.Species;

namespace PetClub.Domain.Volunteer
{
    // доменная модель животного
    public class Pet : Entity<PetId>
    {
        public Pet(PetId id) : base(id)
        {
        }

        private Pet(
            PetId id,
            string? nickname,           // кличка животного
            SpeciesId speciesId,        // вид животного
            BreedId breedId,            // порода животного
            Gender gender,              // пол животного
            string color,
            string description,
            string healthInformation,
            string locationAddress,
            int? weight,
            int? height,
            int? age,
            TriStateBool neutered,                  // кастрировано животное или нет
            TriStateBool vaccinated,                // вакцинировано животное или нет
            AssistanceStatus assistanceStatus,      // статус помощи
            VolunteerId volunteerId,                // владелец животного, ссылка на Volunteer
            Requisites? donationRequisites = null   // Индивидуальные реквизиты для сбора на животное, по умолчанию совпадает с реквизитами волонтера
        ) : base(id)
        {
            Nickname = nickname;
            SpeciesId = speciesId;
            BreedId = breedId;
            Gender = gender;
            Color = color;
            Description = description;
            HealthInformation = healthInformation;
            LocationAddress = locationAddress;
            Weight = weight;
            Height = height;
            Age = age;
            Neutered = neutered;
            Vaccinated = vaccinated;
            AssistanceStatus = assistanceStatus;
            VolunteerId = volunteerId;
            DonationRequisites = donationRequisites;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public string? Nickname { get; private set; } = null;                   // кличка животного
        public SpeciesId SpeciesId { get; }                                     // вид животного, ссылка на Species
        public BreedId BreedId { get; }                                         // порода животного, ссылка на Breed 
        public Gender Gender { get; private set; }                              // пол животного
        public string Color { get; private set; } = string.Empty;               // окрас животного
        public string Description { get; private set; } = string.Empty;         // описание животного
        public string HealthInformation { get; private set; } = string.Empty;   // информация о здоровье животного
        public string LocationAddress { get; private set; } = string.Empty;     // адрес местонахождения животного
        public int? Weight { get; private set; }                                // вес животного
        public int? Height { get; private set; }                                // рост животного
        public int? Age { get; private set; }                                   // возраст животного
        public TriStateBool Neutered { get; private set; }                      // кастрировано животное или нет
        public TriStateBool Vaccinated { get; private set; }                    // вакцинировано животное или нет
        public AssistanceStatus AssistanceStatus { get; private set; }          // статус помощи
        public VolunteerId VolunteerId { get; }                                 // владелец животного, ссылка на Volunteer
        public Requisites? DonationRequisites { get; private set; }             // индивидуальные реквизиты (если отличаются от волонтерских)
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public static Result<Pet> Create(
            string? nickname,
            SpeciesId speciesId,
            BreedId breedId,
            Gender gender,
            string color,
            string description,
            string healthInformation,
            string locationAddress,
            int? weight,
            int? height,
            int? age,
            TriStateBool neutered,
            TriStateBool vaccinated,
            AssistanceStatus assistanceStatus,
            VolunteerId volunteerId,
            Requisites? donationRequisites = null)
        {
            if (speciesId.Value == Guid.Empty)
                return Result.Failure<Pet>("SpeciesId cannot be empty");

            if (breedId.Value == Guid.Empty)
                return Result.Failure<Pet>("BreedId cannot be empty");
            
            if(string.IsNullOrWhiteSpace(color))
                return  Result.Failure<Pet>("Color cannot be empty");
            
            if (string.IsNullOrWhiteSpace(description))
                return Result.Failure<Pet>("Description cannot be empty");
            
            if(string.IsNullOrWhiteSpace(healthInformation))
                return Result.Failure<Pet>("Health information cannot be empty");
            
            if(string.IsNullOrWhiteSpace(locationAddress))
                return Result.Failure<Pet>("Location address cannot be empty");
            
            if (volunteerId.Value == Guid.Empty)
                return Result.Failure<Pet>("VolunteerId cannot be empty");

            return Result.Success(new Pet(
                PetId.NewPetId(),
                nickname,
                speciesId,
                breedId,
                gender,
                color,
                description,
                healthInformation,
                locationAddress,
                weight,
                height,
                age,
                neutered,
                vaccinated,
                assistanceStatus,
                volunteerId,
                donationRequisites));
        }
    }
}