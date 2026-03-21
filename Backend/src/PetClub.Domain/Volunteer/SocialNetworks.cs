using CSharpFunctionalExtensions;

namespace PetClub.Domain.Volunteer;

public record SocialNetworks
{
    private SocialNetworks(string name, string link)
    {
        Name = name;
        Link = link;
    }

    public string Name { get; }
    public string Link { get; }

    public static Result<SocialNetworks> Create(string name, string link)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<SocialNetworks>("Name sociall network cannot be empty");
        
        if (string.IsNullOrWhiteSpace(link))
            return Result.Failure<SocialNetworks>("Link social network cannot be empty");
        
        return Result.Success(new SocialNetworks(name, link));
    }
}