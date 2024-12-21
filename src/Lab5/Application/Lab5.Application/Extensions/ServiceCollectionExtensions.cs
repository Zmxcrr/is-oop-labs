using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Accounts;
using Lab5.Application.Authentication;
using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Authentication;
using Lab5.Application.Contracts.Operations;
using Lab5.Application.Contracts.Users;
using Lab5.Application.Operations;
using Lab5.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection, string password)
    {
        collection.AddScoped<IAuthenticationService, AuthenticationService>(
            p => new AuthenticationService(
                password,
                p.GetRequiredService<IAccountRepository>(),
                p.GetRequiredService<CurrentUserService>()));

        collection.AddScoped<INormalUserService, NormalUserService>();
        collection.AddScoped<IAdminService, AdminService>();

        collection.AddScoped<CurrentUserService>();
        collection.AddScoped<ICurrentUserService>(p => p.GetRequiredService<CurrentUserService>());

        collection.AddScoped<IAccountService, AccountService>();
        collection.AddScoped<IOperationService, OperationService>();

        return collection;
    }
}