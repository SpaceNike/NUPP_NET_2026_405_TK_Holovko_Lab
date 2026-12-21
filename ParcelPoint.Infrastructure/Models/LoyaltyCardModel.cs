namespace ParcelPoint.Infrastructure.Models;

public class LoyaltyCardModel : IEntityModel
{
    public Guid Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
    public string Level { get; set; } = "Basic";

    // один-до-одного з клієнтом
    public Guid CustomerId { get; set; }
    public CustomerModel? Customer { get; set; }
}
