using Payments;
public static class CheckoutEndpoint
{
    public static (int status, string body) ToHttp(object result) => result switch
    {
        Approved approved => (200, $"Paid, transaction {approved.TransactionId}"),
        Declined declined => (402, $"Declined: {declined.Reason}"),        
        _ => throw new InvalidOperationException($"Payment result unknown: {result.GetType().Name}")
    };
}

public static class AuditLog
{
    public static string Describe(object result) => result switch
    {
        Approved approved => $"Payment approved ({approved.TransactionId})",
        Declined declined => $"Payment declined ({declined.Reason})",        
        _ => "Payment result unknown"
    };
}