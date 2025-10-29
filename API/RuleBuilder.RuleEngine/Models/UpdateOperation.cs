namespace RuleBuilder.RuleEngine.Models;


public class UpdateOperation
{
    public string Target { get; set; } = string.Empty;
    public UpdateOperationType Operation { get; set; }
    public List<string> Sources { get; set; } = [];
    public string? Value { get; set; }
}


public enum UpdateOperationType
{
    Prefix = 0,
    Suffix = 1,
     Assign = 2,
    Concatenate = 3,
    SetValue = 4
}


public class UpdateConfiguration
{
    public List<UpdateOperation> Updates { get; set; } = [];
}
