using RuleBuilder.Entities;
using RuleBuilder.Models;
using RuleBuilder.Repositories;

namespace RuleBuilder.Services;

public class RuleBuilderService : IRuleBuilderService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IRuleExecutionLogRepository _ruleExecutionLogRepository;
    private readonly IRuleRepository _ruleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RuleBuilderService(
        ITransactionRepository transactionRepository,
        IRuleExecutionLogRepository ruleExecutionLogRepository,
        IRuleRepository ruleRepository,
        IUnitOfWork unitOfWork
    )
    {
        _transactionRepository = transactionRepository;
        _ruleExecutionLogRepository = ruleExecutionLogRepository;
        _unitOfWork = unitOfWork;
        _ruleRepository = ruleRepository;
    }

    public async Task AddTransactions(List<Transaction> transactions)
    {
        foreach (var transaction in transactions)
        {
            await _transactionRepository.AddAsync(transaction);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<Rule?> GetRuleAsync(int ruleId)
    {
        return await _ruleRepository.GetByIdAsync(ruleId);
    }

    public async Task<IEnumerable<Transaction>> GetTransactions()
    {
        return await _transactionRepository.GetAllAsync();
    }

    public async Task ResetTransactions(List<Transaction> transactions)
    {
        var existingTransactions = await _transactionRepository.GetAllAsync();
        foreach (var transaction in existingTransactions)
        {
            _transactionRepository.Remove(transaction);
        }
        await _transactionRepository.AddRangeAsync(transactions);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> UpdateTransactions(List<UpdateRulesExecutionResult> results)
    {
        for (int i = 0; i < results.Count; i++)
        {
            var result = results[i];
            await _ruleExecutionLogRepository.AddAsync(
                new RuleExecutionLog()
                {
                    RuleId = result.RuleId,
                    ExecutionResult = result.OutcomeCode == OutcomeCode.Passed ? true : false,
                    ReferenceId = result.EntityId.ToString(),
                    EntityTypeName = result.TypeName,
                    JsonData = string.Empty,
                    CreatedAt = DateTime.UtcNow,
                }
            );
        }
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
