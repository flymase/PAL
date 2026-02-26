using System.ComponentModel.DataAnnotations;

namespace PAL.Web.Models.Users;

public sealed class UserFormViewModel
{
    public int Id { get; init; }

    [Required]
    [StringLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Required]
    [StringLength(320)]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;
}
