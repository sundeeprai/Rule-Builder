using Microsoft.EntityFrameworkCore;
using RuleBuilder.Data.Context;
using RuleBuilder.Entities;
using RuleBuilder.Repositories;

namespace RuleBuilder.Data.Repositories;

public class TransactionRepository(RuleBuilderDbContext context) : GenericRepository<Transaction>(context), ITransactionRepository
{
    public override async Task<IEnumerable<Transaction>> GetAllAsync()
    {
        return await _dbSet
            .Include(t => t.TransactionLines)
            .ToListAsync();
    }
}
