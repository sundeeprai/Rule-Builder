using RuleBuilder.Entities;

namespace RuleBuilder.Models;

public class UpdateRulesExecutionResult
{
    public required long EntityId { get; init; }
    public OutcomeCode OutcomeCode { get; set; }
    public required int RuleId { get; set; }
    public required string TypeName { get; set; } = string.Empty;
}

public enum OutcomeCode
{
    Passed,
    Failed
}