using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Services;

public interface IAuthenticationService
{
    Task<User?> ValidateCredentialsAsync(string email, string password);
}
