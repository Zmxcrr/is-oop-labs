using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Models.Users;

public abstract record User
{
    private User() { }

    public sealed record Normal(Account Account) : User;

    public sealed record Admin : User;
}