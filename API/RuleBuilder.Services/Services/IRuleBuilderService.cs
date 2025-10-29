using RuleBuilder.Entities;
using RuleBuilder.Models;

namespace RuleBuilder.Services;

public interface IRuleBuilderService
{
    Task<Rule?> GetRuleAsync(int ruleId);
    Task<IEnumerable<Transaction>> GetTransactions();
    Task<bool> UpdateTransactions(List<UpdateRulesExecutionResult> results);

    Task AddTransactions(List<Transaction> transactions);
    Task ResetTransactions(List<Transaction> transactions);
}
