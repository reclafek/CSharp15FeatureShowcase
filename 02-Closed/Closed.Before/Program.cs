using Billing;

var today = new DateOnly(2026, 12, 14);
Subscription[] subscriptions =
[
    new() { Id = Guid.NewGuid(), Customer = "John Doe", Status = SubscriptionStatus.Trial, TrialEndsAt = today.AddDays(7) },
    new() { Id = Guid.NewGuid(), Customer = "Jane Luck", Status = SubscriptionStatus.Active, RenewsAt = today.AddDays(20) },
    new() { Id = Guid.NewGuid(), Customer = "Bob Smith", Status = SubscriptionStatus.PastDue, PastDueSince = today.AddDays(-5) },
    new() { Id = Guid.NewGuid(), Customer = "Alice Johnson", Status = SubscriptionStatus.Cancelled, CancelledAt = today.AddDays(-10), CancelledReason = "Non-payment" },
    // Add more subscriptions imported from old system but without date RenewsAt for Active
    new() { Id = Guid.NewGuid(), Customer = "Charlie Brown", Status = SubscriptionStatus.Active }
];

foreach (var subscription in subscriptions)
{
    Console.WriteLine($"Customer: {subscription.Customer}:");
    Console.WriteLine($"  job: {BillingJob.NextAction(subscription)}:");

    try
    {
        Console.WriteLine($"  banner: {AccountBanner.For(subscription)}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"  banner: CRASH - {ex.Message}");
    }
}