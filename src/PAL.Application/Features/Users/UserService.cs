using System.Net.Mail;
using PAL.Application.Abstractions;
using PAL.Domain.Entities;

namespace PAL.Application.Features.Users;

public sealed class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return users.Select(MapToDto).ToList();
    }

    public async Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return null;
        }

        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : MapToDto(user);
    }

    public async Task<int> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        var normalized = NormalizeAndValidate(request.FirstName, request.LastName, request.Email);

        var emailExists = await userRepository.EmailExistsAsync(normalized.Email, null, cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException("A user with this email address already exists.");
        }

        var user = new User
        {
            FirstName = normalized.FirstName,
            LastName = normalized.LastName,
            Email = normalized.Email,
            CreatedAtUtc = DateTime.UtcNow
        };

        return await userRepository.CreateAsync(user, cancellationToken);
    }

    public async Task<bool> UpdateUserAsync(UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Id <= 0)
        {
            throw new ArgumentException("User id must be greater than 0.", nameof(request.Id));
        }

        var existing = await userRepository.GetByIdAsync(request.Id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        var normalized = NormalizeAndValidate(request.FirstName, request.LastName, request.Email);

        var emailExists = await userRepository.EmailExistsAsync(normalized.Email, request.Id, cancellationToken);

        if (emailExists)
        {
            throw new InvalidOperationException("A user with this email address already exists.");
        }

        var updated = new User
        {
            Id = existing.Id,
            FirstName = normalized.FirstName,
            LastName = normalized.LastName,
            Email = normalized.Email,
            CreatedAtUtc = existing.CreatedAtUtc
        };

        return await userRepository.UpdateAsync(updated, cancellationToken);
    }

    public Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return Task.FromResult(false);
        }

        return userRepository.DeleteAsync(id, cancellationToken);
    }

    private static (string FirstName, string LastName, string Email) NormalizeAndValidate(string firstName, string lastName, string email)
    {
        var normalizedFirstName = (firstName ?? string.Empty).Trim();
        var normalizedLastName = (lastName ?? string.Empty).Trim();
        var normalizedEmail = (email ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(normalizedFirstName))
        {
            throw new ArgumentException("First name is required.", nameof(firstName));
        }

        if (normalizedFirstName.Length > 100)
        {
            throw new ArgumentException("First name cannot exceed 100 characters.", nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(normalizedLastName))
        {
            throw new ArgumentException("Last name is required.", nameof(lastName));
        }

        if (normalizedLastName.Length > 100)
        {
            throw new ArgumentException("Last name cannot exceed 100 characters.", nameof(lastName));
        }

        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        if (normalizedEmail.Length > 320)
        {
            throw new ArgumentException("Email cannot exceed 320 characters.", nameof(email));
        }

        try
        {
            _ = new MailAddress(normalizedEmail);
        }
        catch (FormatException)
        {
            throw new ArgumentException("Email format is invalid.", nameof(email));
        }

        return (normalizedFirstName, normalizedLastName, normalizedEmail.ToLowerInvariant());
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            CreatedAtUtc = user.CreatedAtUtc
        };
    }
}
