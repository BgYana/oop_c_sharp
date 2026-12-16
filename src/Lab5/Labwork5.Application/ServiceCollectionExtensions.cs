using Labwork5.Application.Contracts.Accounts;
using Labwork5.Application.Contracts.Sessions;
using Labwork5.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Labwork5.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddScoped<IAccountService, AccountService>();
        collection.AddScoped<ISessionService, SessionService>();

        return collection;
    }
}