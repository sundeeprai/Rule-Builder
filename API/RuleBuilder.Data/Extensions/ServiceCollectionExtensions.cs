using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RuleBuilder.Data.Context;
using RuleBuilder.Data.Repositories;
using RuleBuilder.Repositories;

namespace RuleBuilder.Data.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRuleBuilderData(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<RuleBuilderDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IRuleRepository, RuleRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ITransactionLineRepository, TransactionLineRepository>();
        services.AddScoped<IRuleExecutionLogRepository, RuleExecutionLogRepository>();

        return services;
    }
}
