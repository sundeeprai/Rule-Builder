using System;
using Microsoft.Extensions.DependencyInjection;
using RuleBuilder.Services;

namespace RuleBuilder.Dependencies;

public static class Registrations
{
    public static void AddQueryBuilderDependencies(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IRuleBuilderService, RuleBuilderService>();
        serviceCollection.AddScoped<IQueryBuilderFieldService, QueryBuilderFieldService>();
    }
}
