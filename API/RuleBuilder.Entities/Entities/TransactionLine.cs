namespace RuleBuilder.Entities;

public class TransactionLine
{
    public long Id { get; set; }
    public long TransactionId { get; set; }
    public string Account { get; set; }
    public string Reference1 { get; set; }
    public string Reference2 { get; set; }
    public string Reference3 { get; set; }
    public string Reference4 { get; set; }
    public string Reference5 { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime? UpdateAt { get; set; }

    public virtual Transaction Transaction { get; set; }
}
