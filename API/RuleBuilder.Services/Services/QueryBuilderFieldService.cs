using RuleBuilder.Services.Models;

namespace RuleBuilder.Services;

public class QueryBuilderFieldService : IQueryBuilderFieldService
{
    public List<RuleBuilderField> GetTransactionFields()
    {
        var fields = new List<RuleBuilderField>
        {
            // Transaction-level fields
            new RuleBuilderField
            {
                Name = "Market",
                Label = "Market",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "TransactionType",
                Label = "Transaction Type",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "TransactionDate",
                Label = "Transaction Date",
                InputType = "date",
            },
            new RuleBuilderField
            {
                Name = "Reference1",
                Label = "Reference 1",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "Reference2",
                Label = "Reference 2",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "Reference3",
                Label = "Reference 3",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "Reference4",
                Label = "Reference 4",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "Reference5",
                Label = "Reference 5",
                InputType = "text",
            },
            // TransactionLine nested fields with dot notation
            new RuleBuilderField
            {
                Name = "TransactionLines.Account",
                Label = "Line: Account",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "TransactionLines.RouteId",
                Label = "Line: Route ID",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "TransactionLines.Ship",
                Label = "Line: Ship",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "TransactionLines.Reference1",
                Label = "Line: Reference 1",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "TransactionLines.Reference2",
                Label = "Line: Reference 2",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "TransactionLines.Reference3",
                Label = "Line: Reference 3",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "TransactionLines.Reference4",
                Label = "Line: Reference 4",
                InputType = "text",
            },
            new RuleBuilderField
            {
                Name = "TransactionLines.Reference5",
                Label = "Line: Reference 5",
                InputType = "text",
            },
        };

        return fields;
    }
}
