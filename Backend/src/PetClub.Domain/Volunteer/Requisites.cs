using CSharpFunctionalExtensions;

namespace PetClub.Domain.Volunteer;

public record Requisites
{
    private Requisites(
        string bankName,
        string accountNumber,
        string cardNumber,
        string additionalInformation)
    {
        BankName = bankName;
        AccountNumber = accountNumber;
        CardNumber = cardNumber;
        AdditionalInformation = additionalInformation;
    }
    
    public string BankName { get; }
    public string AccountNumber { get; }
    public string CardNumber { get; }
    public string AdditionalInformation { get; }

    public static Result<Requisites> Create(
        string bankName,
        string accountNumber,
        string cardNumber,
        string additionalInformation = "")
    {
        if (string.IsNullOrWhiteSpace(bankName))
            return Result.Failure<Requisites>("Bank name cannot be empty");
            
        if (string.IsNullOrWhiteSpace(accountNumber))
            return Result.Failure<Requisites>("Account number cannot be empty");

        if (string.IsNullOrWhiteSpace(cardNumber))
            return Result.Failure<Requisites>("Card number cannot be empty");

        return Result.Success(new Requisites(
            bankName, 
            accountNumber, 
            cardNumber, 
            additionalInformation));
    }
}
