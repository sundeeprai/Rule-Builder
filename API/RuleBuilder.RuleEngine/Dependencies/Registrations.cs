using Microsoft.Extensions.DependencyInjection;
using RuleBuilder.RuleEngine.Services;

namespace RuleBuilder.RuleEngine.Dependencies;

public static class Registrations
{
    public static void AddRuleEngineDependencies(this IServiceCollection services)
    {
        services.AddScoped<IRuleEngine, Services.RuleEngine>();
    }
}
