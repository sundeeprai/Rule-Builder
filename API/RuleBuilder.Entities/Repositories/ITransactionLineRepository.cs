using RuleBuilder.Entities;

namespace RuleBuilder.Repositories;

public interface ITransactionLineRepository : IGenericRepository<TransactionLine>
{
    Task<IEnumerable<TransactionLine>> GetLinesByTransactionIdAsync(long transactionId);
}
