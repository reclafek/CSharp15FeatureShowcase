namespace Payments;

public record Approved(string TransactionId);
public record Declined(string Reason);
public record RequiresThreeDs(string RedirectUrl);

public class PaymentGateway
{
    public object Authorize(decimal amount)
    {
        if (amount <= 0)
        {
            return new Declined("Invalid amount");
        }
        if (amount >= 1000)
        {
            return new RequiresThreeDs($"https://bank.example.com/3ds/{Guid.NewGuid():N}");
        }
        // Simulate successful authorization
        return new Approved($"tx_{Guid.NewGuid():N}"[..11]);
    }
}
