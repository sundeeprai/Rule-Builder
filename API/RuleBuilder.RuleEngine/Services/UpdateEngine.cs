using System.Reflection;
using RuleBuilder.Entities;
using RuleBuilder.RuleEngine.Models;

namespace RuleBuilder.RuleEngine.Services;

/// <summary>
/// Engine for applying update operations to entities based on JSON configuration
/// </summary>
public class UpdateEngine
{
    /// <summary>
    /// Applies update operations to a Transaction entity
    /// </summary>
    public ApplyRuleResult<Transaction> ApplyUpdates(
        Transaction transaction,
        UpdateConfiguration config
    )
    {
        try
        {
            var errors = new List<string>();

            foreach (var update in config.Updates)
            {
                try
                {
                    ApplyUpdate(transaction, update);
                }
                catch (Exception ex)
                {
                    errors.Add($"Error applying update to {update.Target}: {ex.Message}");
                }
            }

            return new ApplyRuleResult<Transaction>
            {
                IsValid = errors.Count == 0,
                OutcomeCode = errors.Count == 0 ? RuleOutcomeCode.Passed : RuleOutcomeCode.Error,
                Message =
                    errors.Count == 0
                        ? "Updates applied successfully"
                        : $"Updates completed with {errors.Count} error(s): {string.Join("; ", errors)}",
                Entity = transaction,
            };
        }
        catch (Exception ex)
        {
            return new ApplyRuleResult<Transaction>
            {
                IsValid = false,
                OutcomeCode = RuleOutcomeCode.Error,
                Message = $"Failed to apply updates: {ex.Message}",
                Entity = transaction,
            };
        }
    }

    private void ApplyUpdate(Transaction transaction, UpdateOperation update)
    {
        var (entityType, propertyPath) = ParseTarget(update.Target);

        if (entityType == "Transaction")
        {
            ApplyToTransaction(transaction, propertyPath, update);
        }
        else if (entityType == "TransactionLines" || entityType == "TransactionLine")
        {
            // Apply to all transaction lines
            if (transaction.TransactionLines != null)
            {
                foreach (var line in transaction.TransactionLines)
                {
                    ApplyToTransactionLine(transaction, line, propertyPath, update);
                }
            }
        }
        else
        {
            throw new InvalidOperationException($"Unknown entity type: {entityType}");
        }
    }

    private void ApplyToTransaction(
        Transaction transaction,
        string propertyName,
        UpdateOperation update
    )
    {
        var value = CalculateValue(transaction, null, update);
        SetPropertyValue(transaction, propertyName, value);
    }

    private void ApplyToTransactionLine(
        Transaction transaction,
        TransactionLine line,
        string propertyName,
        UpdateOperation update
    )
    {
        var value = CalculateValue(transaction, line, update);
        SetPropertyValue(line, propertyName, value);
    }

    private string CalculateValue(
        Transaction transaction,
        TransactionLine? line,
        UpdateOperation update
    )
    {
        return update.Operation switch
        {
            UpdateOperationType.Prefix => CalculatePrefix(transaction, line, update),
            UpdateOperationType.Suffix => CalculateSuffix(transaction, line, update),
            UpdateOperationType.Assign => CalculateAssign(transaction, line, update),
            UpdateOperationType.Concatenate => CalculateConcatenate(transaction, line, update),
            UpdateOperationType.SetValue => update.Value ?? string.Empty,
            _ => throw new InvalidOperationException($"Unknown operation type: {update.Operation}"),
        };
    }

    private string CalculatePrefix(
        Transaction transaction,
        TransactionLine? line,
        UpdateOperation update
    )
    {
        var sourceValue = GetSourceValue(
            transaction,
            line,
            update.Sources.FirstOrDefault() ?? string.Empty
        );
        return $"{update.Value ?? string.Empty}{sourceValue}";
    }

    private string CalculateSuffix(
        Transaction transaction,
        TransactionLine? line,
        UpdateOperation update
    )
    {
        var sourceValue = GetSourceValue(
            transaction,
            line,
            update.Sources.FirstOrDefault() ?? string.Empty
        );
        return $"{sourceValue}{update.Value ?? string.Empty}";
    }

    private string CalculateAssign(
        Transaction transaction,
        TransactionLine? line,
        UpdateOperation update
    )
    {
        return GetSourceValue(transaction, line, update.Sources.FirstOrDefault() ?? string.Empty);
    }

    private string CalculateConcatenate(
        Transaction transaction,
        TransactionLine? line,
        UpdateOperation update
    )
    {
        var values = update
            .Sources.Select(source => GetSourceValue(transaction, line, source))
            .Where(v => !string.IsNullOrEmpty(v));

        return string.Join(update.Value ?? string.Empty, values);
    }

    private string GetSourceValue(Transaction transaction, TransactionLine? line, string sourcePath)
    {
        if (string.IsNullOrEmpty(sourcePath))
            return string.Empty;

        var (entityType, propertyName) = ParseTarget(sourcePath);

        object? entity = entityType switch
        {
            "Transaction" => transaction,
            "TransactionLine" or "TransactionLines" => line,
            _ => throw new InvalidOperationException($"Unknown source entity type: {entityType}"),
        };

        if (entity == null)
            return string.Empty;

        return GetPropertyValue(entity, propertyName) ?? string.Empty;
    }

    private (string EntityType, string PropertyPath) ParseTarget(string target)
    {
        // Parse formats like:
        // - "Transaction.Reference4"
        // - "TransactionLines.Reference4" or "TransactionLine.Reference4"
        // - "Reference4" (defaults to Transaction)

        if (!target.Contains('.'))
        {
            // Default to Transaction if no entity specified
            return ("Transaction", target);
        }

        var parts = target.Split('.');
        var entityPart = parts[0];
        var propertyPath = string.Join(".", parts.Skip(1));

        return (entityPart, propertyPath);
    }

    private string? GetPropertyValue(object entity, string propertyName)
    {
        var property = entity
            .GetType()
            .GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);

        if (property == null)
            throw new InvalidOperationException(
                $"Property '{propertyName}' not found on {entity.GetType().Name}"
            );

        return property.GetValue(entity)?.ToString();
    }

    private void SetPropertyValue(object entity, string propertyName, string value)
    {
        var property = entity
            .GetType()
            .GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);

        if (property == null)
            throw new InvalidOperationException(
                $"Property '{propertyName}' not found on {entity.GetType().Name}"
            );

        if (!property.CanWrite)
            throw new InvalidOperationException($"Property '{propertyName}' is read-only");

        // Convert value to property type if needed
        object? convertedValue = property.PropertyType switch
        {
            Type t when t == typeof(string) => value,
            Type t when t == typeof(int) => int.TryParse(value, out var i) ? i : 0,
            Type t when t == typeof(long) => long.TryParse(value, out var l) ? l : 0L,
            Type t when t == typeof(DateTime) => DateTime.TryParse(value, out var d)
                ? d
                : DateTime.MinValue,
            Type t when t == typeof(DateTime?) => DateTime.TryParse(value, out var d) ? d : null,
            _ => value,
        };

        property.SetValue(entity, convertedValue);
    }
}
