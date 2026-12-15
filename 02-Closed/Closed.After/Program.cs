using Billing;

var today = new DateOnly(2026, 12, 14);
Subscription[] subscriptions =
[
    new Trial(Guid.NewGuid(), "John Doe", today.AddDays(7)),
    new Active(Guid.NewGuid(), "Jane Luck", today.AddDays(20)),
    new PastDue(Guid.NewGuid(), "Bob Smith", today.AddDays(-5)),
    new Cancelled(Guid.NewGuid(), "Alice Johnson", today.AddDays(-10), "Non-payment"),        
];

foreach (var subscription in subscriptions)
{
    Console.WriteLine($"Customer: {subscription.Customer}:");
    Console.WriteLine($"  job: {BillingJob.NextAction(subscription)}:");    
    Console.WriteLine($"  banner: {AccountBanner.For(subscription)}");    
}