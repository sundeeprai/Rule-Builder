namespace RuleBuilder.RuleEngine.Models;

public enum RuleOutcomeCode
{
    Passed,
    Failed,
    Error
}
public class ApplyRuleResult
{
    public bool IsValid { get; set; }
    public string Message { get; set; } = string.Empty;
    public RuleOutcomeCode OutcomeCode { get; set; }
}

public class ApplyRuleResult<T> : ApplyRuleResult
{
    public T? Entity { get; set; }
    public int? EntityIndex { get; set; }
    public long? LineId { get; set; }
}

public class BatchApplyRuleResult<T>
{
    public IEnumerable<ApplyRuleResult<T>> Results { get; set; } = new List<ApplyRuleResult<T>>();
    public int TotalEntities { get; set; }
    public int ValidEntities { get; set; }
    public int InvalidEntities { get; set; }
    public bool AllValid => ValidEntities == TotalEntities;
    public bool AnyValid => ValidEntities > 0;
    public string Summary => $"{ValidEntities}/{TotalEntities} entities passed validation";
}