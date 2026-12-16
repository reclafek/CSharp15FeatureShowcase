using System.Security.Claims;

namespace ExtensionIndexer;

public static class ClaimsPrincipalExtensions
{
    extension(ClaimsPrincipal user)
    {
        public string? this[string claimType] => user.FindFirst(claimType)?.Value;
    }
}
