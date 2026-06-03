using Cashflow.db;
using Cashflow.Models.Contract;
using Cashflow.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Cashflow.API.Services;

public class UsersService : UserServiceContract
{
    private readonly CashflowDbContext _dbContext;

    public UsersService(CashflowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public override async Task<UserResponseDTO> CreateUser(
        UserCreateDTO userDTO)
    {
        var emailExists = await _dbContext.Users
            .AnyAsync(u =>
                u.Email == userDTO.Email &&
                u.DeletedAt == null);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "Email already exists.");
        }

        var user = new User
        {
            Name = userDTO.Name,
            Email = userDTO.Email,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);

        await _dbContext.SaveChangesAsync();

        return ToResponse(user);
    }

    public override async Task<UserResponseDTO> GetUserById(
        int id)
    {
        var user = await GetActiveUser(id);

        return ToResponse(user);
    }

    public override async Task<List<UserResponseDTO>> GetAllUsers()
    {
        return await _dbContext.Users
            .Where(u => u.DeletedAt == null)
            .Select(u => new UserResponseDTO
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email
            })
            .ToListAsync();
    }

    public override async Task<UserResponseDTO> UpdateUser(
        int id,
        UserCreateDTO userDTO)
    {
        var user = await GetActiveUser(id);

        var emailExists = await _dbContext.Users
            .AnyAsync(u =>
                u.Email == userDTO.Email &&
                u.Id != id &&
                u.DeletedAt == null);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "Email already exists.");
        }

        user.Name = userDTO.Name;
        user.Email = userDTO.Email;
        user.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return ToResponse(user);
    }

    public override async Task DeleteUserById(int id)
    {
        var user = await GetActiveUser(id);

        user.DeletedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
    }

    private async Task<User> GetActiveUser(int id)
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(u =>
                u.Id == id &&
                u.DeletedAt == null)
            ?? throw new KeyNotFoundException(
                $"User with id {id} not found.");
    }

    private static UserResponseDTO ToResponse(User user)
    {
        return new UserResponseDTO
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }
}