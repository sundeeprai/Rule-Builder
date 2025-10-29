using RuleBuilder.Services.Models;

namespace RuleBuilder.Services;

public interface IQueryBuilderFieldService
{
    List<RuleBuilderField> GetTransactionFields();
}
