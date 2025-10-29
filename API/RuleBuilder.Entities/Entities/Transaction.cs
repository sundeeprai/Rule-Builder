namespace RuleBuilder.Entities;

public class Transaction
{
    public long Id { get; set; }
    public string Market { get; set; }
    public string TransactionType { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Reference1 { get; set; }
    public string Reference2 { get; set; }
    public string Reference3 { get; set; }
    public string Reference4 { get; set; }
    public string Reference5 { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime? UpdateAt { get; set; }
    
    public virtual ICollection<TransactionLine> TransactionLines { get; set; }
}