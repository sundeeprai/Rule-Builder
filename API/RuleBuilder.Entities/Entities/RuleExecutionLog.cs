namespace RuleBuilder.Entities;

public class RuleExecutionLog
{
    public long Id { get; set; }
    public int RuleId { get; set; }
    public string ReferenceId { get; set; } = string.Empty;
    public string EntityTypeName { get; set; } = string.Empty;
    public string JsonData { get; set; } = string.Empty;
    public bool ExecutionResult { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public virtual Rule? Rule { get; set; }
}
