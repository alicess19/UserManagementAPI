using System.Collections.Concurrent;
using UserManagementAPI.DTOs;
using UserManagementAPI.Exceptions;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService : IUserService
{
    private readonly ConcurrentDictionary<int, User> users = new();
    private int nextId;

    public UserService()
    {
        Create(new CreateUserDto
        {
            Name = "Emma Carter",
            Email = "emma.carter@example.com",
            Department = "Information Technology"
        });

        Create(new CreateUserDto
        {
            Name = "Daniel Brooks",
            Email = "daniel.brooks@example.com",
            Department = "Human Resources"
        });
    }

    public IReadOnlyCollection<User> GetAll()
    {
        return users.Values.OrderBy(user => user.Id).ToArray();
    }

    public User GetById(int id)
    {
        if (!users.TryGetValue(id, out var user))
        {
            throw new NotFoundException($"User with ID {id} was not found.");
        }

        return user;
    }

    public User Create(CreateUserDto dto)
    {
        var normalizedEmail = NormalizeEmail(dto.Email);

        if (EmailExists(normalizedEmail))
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var id = Interlocked.Increment(ref nextId);

        var user = new User
        {
            Id = id,
            Name = dto.Name.Trim(),
            Email = normalizedEmail,
            Department = dto.Department.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        users[id] = user;

        return user;
    }

    public User Update(int id, UpdateUserDto dto)
    {
        var existingUser = GetById(id);
        var normalizedEmail = NormalizeEmail(dto.Email);

        if (EmailExists(normalizedEmail, id))
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var updatedUser = new User
        {
            Id = existingUser.Id,
            Name = dto.Name.Trim(),
            Email = normalizedEmail,
            Department = dto.Department.Trim(),
            CreatedAt = existingUser.CreatedAt
        };

        users[id] = updatedUser;

        return updatedUser;
    }

    public void Delete(int id)
    {
        if (!users.TryRemove(id, out _))
        {
            throw new NotFoundException($"User with ID {id} was not found.");
        }
    }

    private bool EmailExists(string email, int? excludedUserId = null)
    {
        return users.Values.Any(user =>
            user.Id != excludedUserId &&
            string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase));
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}