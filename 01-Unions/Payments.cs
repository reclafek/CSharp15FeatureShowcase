namespace Payments;

public record Approved(string TransactionId);
public record Declined(string Reason);
public record RequiresThreeDs(string RedirectUrl);
public union PaymentGatewayResult(Approved, Declined, RequiresThreeDs)
{
    public (int status, string body) ToHttp() => this switch
    {
        Approved approved => (200, $"Paid, transaction {approved.TransactionId}"),
        Declined declined => (402, $"Declined: {declined.Reason}"),
        RequiresThreeDs requiresThreeDs => (202, "3D Secure required")
    };

    public string Describe() => this switch
    {
        Approved approved => $"Payment approved ({approved.TransactionId})",
        Declined declined => $"Payment declined ({declined.Reason})",
        RequiresThreeDs requiresThreeDs => "Payment requires 3D Secure"
    };
};
public class PaymentGateway
{
    public PaymentGatewayResult Authorize(decimal amount)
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
