using System.Security.Claims;
using ExtensionIndexer;

var user = new ClaimsPrincipal(
    new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, "42"),
            new Claim(ClaimTypes.Email, "john.doe@example.com"),
            new Claim("tenant", "scarpa")
        ], "test"));

Console.WriteLine(Greeting(user));
Console.WriteLine(AuditLine(user));
Console.WriteLine(TenantKey(user));

static string Greeting(ClaimsPrincipal user)
{
    var email = user[ClaimTypes.Email]
        ?? throw new InvalidOperationException("Email claim is missing");
    return $"Hello {email}!";
}
static string AuditLine(ClaimsPrincipal user)
{
    var id = user[ClaimTypes.NameIdentifier];
    var tenant = user["tenant"];

    return $"User {id} from tenant {tenant}.";
}
static string TenantKey(ClaimsPrincipal user) =>
    $"cache: {user["tenant"]}:{user[ClaimTypes.NameIdentifier]}";

