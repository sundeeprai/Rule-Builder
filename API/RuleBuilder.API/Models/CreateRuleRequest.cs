using RuleBuilder.RuleEngine.Models;

namespace RuleBuilder.API.Models;

public sealed record CreateRuleRequest
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string RuleJson { get; init; } = string.Empty;
    public List<UpdateOperation>? Updates { get; init; }
    public string Type { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}
