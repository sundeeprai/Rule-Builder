using Microsoft.EntityFrameworkCore;
using RuleBuilder.Data.Context;
using RuleBuilder.Entities;
using RuleBuilder.Repositories;

namespace RuleBuilder.Data.Repositories;

public class TransactionLineRepository(RuleBuilderDbContext context) : GenericRepository<TransactionLine>(context), ITransactionLineRepository
{
    public async Task<IEnumerable<TransactionLine>> GetLinesByTransactionIdAsync(long transactionId)
    {
        return await _dbSet
            .Where(tl => tl.TransactionId == transactionId)
            .OrderBy(tl => tl.Id)
            .ToListAsync();
    }
}
