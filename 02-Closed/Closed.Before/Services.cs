namespace Billing;

public static class AccountBanner
{
    public static string For(Subscription subscription) => subscription.Status switch
    {
        SubscriptionStatus.Trial => $"Trial ends on {subscription.TrialEndsAt!.Value:yyyy-MM-dd}",
        SubscriptionStatus.Active => $"Renews on {subscription.RenewsAt!.Value:yyyy-MM-dd}",
        SubscriptionStatus.PastDue => $"Past due since {subscription.PastDueSince!.Value:yyyy-MM-dd} - update your payment method",
        _ => "Your subscription is not active"
    };
}
public static class BillingJob
{
    public static string NextAction(Subscription subscription) => subscription.Status switch
    {
        SubscriptionStatus.Trial => "Send trial reminder",
        SubscriptionStatus.Active => "Renew subscription",
        SubscriptionStatus.PastDue => "Send past due notice",
        _ => "nothing to do"
    };
}
