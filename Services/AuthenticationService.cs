using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly WmsDbContext _db;

    public AuthenticationService(WmsDbContext db) => _db = db;

    public async Task<User?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email);
        return user is not null && PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }
}
