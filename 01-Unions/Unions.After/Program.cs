using Payments;

var gateway = new PaymentGateway();

foreach (var amount in new[] { 49.99m, -5m, 1200m })
{
    var result = gateway.Authorize(amount);
    
    Console.WriteLine($"Amount: {amount}:");
    Console.WriteLine($"  audit: {result.Describe()}");

    try
    {
        var (status, body) = result.ToHttp();
        Console.WriteLine($"  http {status}: {body}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"  http 500: {ex.Message}");
    }   
}