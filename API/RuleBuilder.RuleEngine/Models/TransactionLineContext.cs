using RuleBuilder.Entities;

namespace RuleBuilder.RuleEngine.Models;


public class TransactionLineContext
{
    public Transaction Transaction { get; set; } = null!;
    public TransactionLine Line { get; set; } = null!;
}
