namespace PAL.Application.Features.Users;

public sealed class UserDto
{
    public int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
