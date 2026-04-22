using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Domain.Services;

public static class UserAuthorizationService
{
    public static void EnsureCanManageSales(User? user)
    {
        EnsureActive(user);
        EnsureManagerOrAdmin(user!);
    }

    public static void EnsureCanManageProducts(User? user)
    {
        EnsureActive(user);
        EnsureManagerOrAdmin(user!);
    }

    private static void EnsureActive(User? user)
    {
        if (user is null)
            throw new UnauthorizedAccessException("Authenticated user was not found");

        if (user.Status != UserStatus.Active)
            throw new UnauthorizedAccessException("User is not active");
    }

    private static void EnsureManagerOrAdmin(User user)
    {
        if (user.Role is not (UserRole.Manager or UserRole.Admin))
            throw new UnauthorizedAccessException("User role is not allowed for this operation");
    }
}
