namespace Billing;

public static class AccountBanner
{
    public static string For(Subscription subscription) => subscription switch
    {
        Trial t => $"Trial ends on {t.EndsAt:yyyy-MM-dd}",
        Active a => $"Renews on {a.RenewsAt:yyyy-MM-dd}",
        PastDue p => $"Past due since {p.Since:yyyy-MM-dd} - update your payment method",
        Cancelled  => "Your subscription has been cancelled",        
    };
}
public static class BillingJob
{
    public static string NextAction(Subscription subscription) => subscription switch
    {
        Trial => "Send trial reminder",
        Active => "Renew subscription",
        PastDue => "Send past due notice",
        Cancelled => "nothing to do"
    };
}
