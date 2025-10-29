using Microsoft.EntityFrameworkCore;
using RuleBuilder.Data.Context;
using RuleBuilder.Entities;
using RuleBuilder.Repositories;

namespace RuleBuilder.Data.Repositories;

public class RuleRepository(RuleBuilderDbContext context) : GenericRepository<Rule>(context), IRuleRepository
{
}
