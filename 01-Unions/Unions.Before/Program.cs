using Payments;

var gateway = new PaymentGateway();

foreach (var amount in new[] { 49.99m, -5m, 1200m })
{
    var result = gateway.Authorize(amount);

    Console.WriteLine($"Amount: {amount}:");
    Console.WriteLine($"  audit: {AuditLog.Describe(result)}");

    try
    {
        var (status, body) = CheckoutEndpoint.ToHttp(result);
        Console.WriteLine($"  http {status}: {body}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"  http 500: {ex.Message}");
    }
}