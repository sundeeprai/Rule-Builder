namespace RuleBuilder.Services.Models;

public class RuleBuilderField
{
    public required string Name { get; set; }
    public required string Label { get; set; }
    public required string InputType { get; set; }
    public List<RuleBuilderOperator>? Operators { get; set; }
}

public class RuleBuilderOperator
{
    public required string Name { get; set; }
    public required string Label { get; set; }
}
