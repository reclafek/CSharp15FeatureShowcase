namespace Billing;

public closed record Subscription(Guid Id, string Customer);

public record Trial(Guid Id, string Customer, DateOnly EndsAt) : Subscription(Id, Customer);
public record Active(Guid Id, string Customer, DateOnly RenewsAt) : Subscription(Id, Customer);
public record PastDue(Guid Id, string Customer, DateOnly Since) : Subscription(Id, Customer);
public record Cancelled(Guid Id, string Customer, DateOnly At, string Reason) : Subscription(Id, Customer);
