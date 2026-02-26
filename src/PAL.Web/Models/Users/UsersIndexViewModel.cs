namespace PAL.Web.Models.Users;

public sealed class UsersIndexViewModel
{
    public required IReadOnlyList<UserListItemViewModel> Users { get; init; }
}
