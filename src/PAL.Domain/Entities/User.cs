namespace PAL.Domain.Entities;

public sealed class User
{
    public int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
