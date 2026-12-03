using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> CreateUserAsync(User createUserDTO)
    {
        ArgumentNullException.ThrowIfNull(createUserDTO);

        await _context.Users.AddAsync(createUserDTO);
        await _context.SaveChangesAsync();

        return createUserDTO.Id;
    }

    public async Task<User> GetUserByIdAsync(Guid id)
    {
        return await _context.Users.FindAsync(id)
            ?? throw new KeyNotFoundException($"Usuário com o id '{id}' não foi encontrado.");
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task UpdateUserAsync(Guid id, User updateUserDTO)
    {
        ArgumentNullException.ThrowIfNull(updateUserDTO);

        var user = await _context.Users.FindAsync(id)
            ?? throw new KeyNotFoundException($"Usuário com o id '{id}' não foi encontrado.");

        _context.Entry(user).Property(existing => existing.Name).CurrentValue = updateUserDTO.Name;
        _context.Entry(user).Property(existing => existing.Email).CurrentValue = updateUserDTO.Email;
        _context.Entry(user).Property(existing => existing.Password).CurrentValue = updateUserDTO.Password;
        _context.Entry(user).Property(existing => existing.CPF).CurrentValue = updateUserDTO.CPF;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id)
            ?? throw new KeyNotFoundException($"Usuário com o id '{id}' não foi encontrado.");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }
}
