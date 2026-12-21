namespace ParcelPoint.Infrastructure.Models;

public class CustomerModel : PersonModel
{
    public string Email { get; set; } = string.Empty;
    public int LoyaltyPoints { get; set; }
    public DateTime RegisteredAt { get; set; }

    // один-до-одного: у клієнта одна бонусна картка
    public LoyaltyCardModel? LoyaltyCard { get; set; }

    // один-до-багатьох: клієнт отримує багато посилок
    public List<ParcelModel> Parcels { get; set; } = new();
}
