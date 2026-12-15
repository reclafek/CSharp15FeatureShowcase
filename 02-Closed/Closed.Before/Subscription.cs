namespace Billing;

public enum  SubscriptionStatus
{
    Trial,
    Active,
    PastDue,
    Cancelled
}
public class Subscription
{
    public required Guid Id { get; init; }
    public required string Customer { get; init; }
    public required SubscriptionStatus Status { get; init; }

    public DateOnly? TrialEndsAt { get; init; }
    public DateOnly? RenewsAt { get; init; }
    public DateOnly? PastDueSince { get; init; }
    public DateOnly? CancelledAt { get; init; }
    public string? CancelledReason { get; init; }
}
