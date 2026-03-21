namespace PetClub.Domain.Volunteer;

public enum AssistanceStatus
{
    OwnerSearch,    // Поиск хозяина
    RequiredTherapy,// Требуется лечение
    Adopted,        // Пристроен
    InFosterCare,   // На передержке
    Deceased        // Умер
}