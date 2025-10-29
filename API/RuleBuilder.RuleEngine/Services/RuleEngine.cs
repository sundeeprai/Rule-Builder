using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Json.Logic;
using RuleBuilder.Entities;
using RuleBuilder.RuleEngine.Models;
using Rule = RuleBuilder.Entities.Rule;

namespace RuleBuilder.RuleEngine.Services;

internal class RuleEngine : IRuleEngine
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private ApplyRuleResult<T> ApplyRule<T>(T entity, Rule rule)
    {
        var ruleNode = JsonNode.Parse(rule.RuleJson);
        var entityNode = JsonNode.Parse(JsonSerializer.Serialize(entity, _jsonOptions));

        var result = JsonLogic.Apply(ruleNode, entityNode);
        var isValid = ParseResultAsBool(result);
        return new ApplyRuleResult<T>
        {
            IsValid = isValid,
            Message = isValid ? "Rule applied successfully" : "Rule application failed",
            Entity = entity,
        };
    }

    private BatchApplyRuleResult<T> ApplyRuleToList<T>(IEnumerable<T> entities, Rule rule)
    {
        var entityList = entities.ToList();
        var results = new List<ApplyRuleResult<T>>();

        for (int i = 0; i < entityList.Count; i++)
        {
            try
            {
                var ruleNode = JsonNode.Parse(rule.RuleJson);
                var entityNode = JsonNode.Parse(
                    JsonSerializer.Serialize(entityList[i], _jsonOptions)
                );

                var result = JsonLogic.Apply(ruleNode, entityNode);
                var isValid = ParseResultAsBool(result);

                results.Add(
                    new ApplyRuleResult<T>
                    {
                        IsValid = isValid,
                        OutcomeCode = isValid ? RuleOutcomeCode.Passed : RuleOutcomeCode.Failed,
                        Entity = entityList[i],
                        EntityIndex = i,
                    }
                );
            }
            catch (Exception ex)
            {
                results.Add(
                    new ApplyRuleResult<T>
                    {
                        IsValid = false,
                        OutcomeCode = RuleOutcomeCode.Error,
                        Message = $"Error applying rule: {ex.Message}",
                        Entity = entityList[i],
                        EntityIndex = i,
                    }
                );
            }
        }

        var validCount = results.Count(r => r.IsValid);
        return new BatchApplyRuleResult<T>
        {
            Results = results,
            TotalEntities = entityList.Count,
            ValidEntities = validCount,
            InvalidEntities = entityList.Count - validCount,
        };
    }

    public async Task<ApplyRuleResult> ApplyRuleAsync<T>(T entity, Rule rule)
    {
        return await Task.Run(() => ApplyRule(entity, rule));
    }

    public async Task<BatchApplyRuleResult<T>> ApplyRuleToListAsync<T>(
        IEnumerable<T> entities,
        Rule rule
    )
    {
        return await Task.Run(() => ApplyRuleToList(entities, rule));
    }

    private static bool ParseResultAsBool(JsonNode? result)
    {
        if (result == null)
            return false;

        // Handle different JSON value types
        return result switch
        {
            JsonValue jsonValue when jsonValue.TryGetValue<bool>(out var boolValue) => boolValue,
            _ => false,
        };
    }

    public async Task<ApplyRuleResult<T>> ApplyRuleResult<T>(T entity, Rule rule)
    {
        return await Task.Run(() =>
        {
            // First, check if the rule condition passes
            var ruleResult = ApplyRule(entity, rule);

            if (!ruleResult.IsValid)
            {
                // Rule condition not met, return without applying updates
                return new ApplyRuleResult<T>
                {
                    IsValid = false,
                    OutcomeCode = RuleOutcomeCode.Failed,
                    Message = "Rule condition not met, updates not applied",
                    Entity = entity
                };
            }

            // Rule passed, now apply the updates if UpdateJson is present
            if (entity is Transaction transaction && !string.IsNullOrEmpty(rule.UpdateJson))
            {
                try
                {
                    var updateConfig = JsonSerializer.Deserialize<UpdateConfiguration>(
                        rule.UpdateJson,
                        _jsonOptions
                    );

                    if (updateConfig == null)
                    {
                        return new ApplyRuleResult<T>
                        {
                            IsValid = false,
                            OutcomeCode = RuleOutcomeCode.Error,
                            Message = "Failed to parse update configuration",
                            Entity = entity
                        };
                    }

                    var updateEngine = new UpdateEngine();
                    var updateResult = updateEngine.ApplyUpdates(transaction, updateConfig);

                    // Cast the result back to T
                    return new ApplyRuleResult<T>
                    {
                        IsValid = updateResult.IsValid,
                        OutcomeCode = updateResult.OutcomeCode,
                        Message = $"Rule passed. {updateResult.Message}",
                        Entity = (T)(object)updateResult.Entity
                    };
                }
                catch (Exception ex)
                {
                    return new ApplyRuleResult<T>
                    {
                        IsValid = false,
                        OutcomeCode = RuleOutcomeCode.Error,
                        Message = $"Error applying updates: {ex.Message}",
                        Entity = entity
                    };
                }
            }

            return new ApplyRuleResult<T>
            {
                IsValid = false,
                OutcomeCode = RuleOutcomeCode.Error,
                Message = $"Update rules are only supported for Transaction entities. Entity type: {typeof(T).Name}",
                Entity = entity
            };
        });
    }

    public async Task<BatchApplyRuleResult<TransactionLine>> ApplyRuleToTransactionLinesAsync(
        Transaction transaction,
        Rule rule
    )
    {
        return await Task.Run(() =>
        {
            var results = new List<ApplyRuleResult<TransactionLine>>();

            if (transaction.TransactionLines == null || !transaction.TransactionLines.Any())
            {
                return new BatchApplyRuleResult<TransactionLine>
                {
                    Results = results,
                    TotalEntities = 0,
                    ValidEntities = 0,
                    InvalidEntities = 0
                };
            }

            var lines = transaction.TransactionLines.ToList();

            for (int i = 0; i < lines.Count; i++)
            {
                var line = lines[i];

                try
                {
                    // Create a combined context with both Transaction and Line
                    var context = new TransactionLineContext
                    {
                        Transaction = transaction,
                        Line = line
                    };

                    var ruleNode = JsonNode.Parse(rule.RuleJson);
                    var entityNode = JsonNode.Parse(JsonSerializer.Serialize(context, _jsonOptions));

                    var result = JsonLogic.Apply(ruleNode, entityNode);
                    var isValid = ParseResultAsBool(result);

                    results.Add(
                        new ApplyRuleResult<TransactionLine>
                        {
                            IsValid = isValid,
                            OutcomeCode = isValid ? RuleOutcomeCode.Passed : RuleOutcomeCode.Failed,
                            Message = isValid
                                ? $"Line {line.Id} passed validation"
                                : $"Line {line.Id} failed validation",
                            Entity = line,
                            EntityIndex = i,
                            LineId = line.Id
                        }
                    );
                }
                catch (Exception ex)
                {
                    results.Add(
                        new ApplyRuleResult<TransactionLine>
                        {
                            IsValid = false,
                            OutcomeCode = RuleOutcomeCode.Error,
                            Message = $"Error applying rule to line {line.Id}: {ex.Message}",
                            Entity = line,
                            EntityIndex = i,
                            LineId = line.Id
                        }
                    );
                }
            }

            var validCount = results.Count(r => r.IsValid);
            return new BatchApplyRuleResult<TransactionLine>
            {
                Results = results,
                TotalEntities = lines.Count,
                ValidEntities = validCount,
                InvalidEntities = lines.Count - validCount
            };
        });
    }
}

