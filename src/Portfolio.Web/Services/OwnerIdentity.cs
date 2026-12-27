using System.Security.Claims;

namespace Portfolio.Web.Services;

public static class OwnerIdentity
{
    public static bool IsOwner(this ClaimsPrincipal user) => user.Identity?.IsAuthenticated == true;
}
