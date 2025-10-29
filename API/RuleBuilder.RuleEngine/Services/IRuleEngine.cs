using RuleBuilder.Entities;
using RuleBuilder.RuleEngine.Models;

namespace RuleBuilder.RuleEngine.Services;

public interface IRuleEngine
{
    Task<ApplyRuleResult> ApplyRuleAsync<T>(T entity, Rule rule);
    Task<BatchApplyRuleResult<T>> ApplyRuleToListAsync<T>(IEnumerable<T> entities, Rule rule);
    Task<ApplyRuleResult<T>> ApplyRuleResult<T>(T entity, Rule rule);
    Task<BatchApplyRuleResult<TransactionLine>> ApplyRuleToTransactionLinesAsync(
        Transaction transaction,
        Rule rule
    );
}
