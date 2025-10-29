using Microsoft.EntityFrameworkCore;
using RuleBuilder.Data.Context;
using RuleBuilder.Entities;
using RuleBuilder.Repositories;

namespace RuleBuilder.Data.Repositories;

public class RuleExecutionLogRepository : GenericRepository<RuleExecutionLog>, IRuleExecutionLogRepository
{
    public RuleExecutionLogRepository(RuleBuilderDbContext context) : base(context)
    {
    }
}
