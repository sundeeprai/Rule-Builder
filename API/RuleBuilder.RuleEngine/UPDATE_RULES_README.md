# Update Rules - JSON Configuration Guide

## Overview

The Update Rules system allows you to apply conditional transformations to Transaction entities based on JSON Logic rules. When a rule condition passes, the system applies a set of update operations defined in a JSON configuration.

## How It Works

1. **Rule Condition**: The `RuleJson` is evaluated using JsonLogic
2. **Conditional Updates**: If the rule passes, the `UpdateJson` operations are applied
3. **Multiple Operations**: You can chain multiple update operations in a single rule

## Usage

```csharp
var updateRule = new UpdateRule
{
    Name = "My Update Rule",
    RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",  // Condition
    UpdateJson = @"{ ""updates"": [ /* operations */ ] }",        // Updates
    Type = "Transaction",
    IsActive = true
};

var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);
```

## Update Operations

### 1. Prefix Operation

Adds a prefix to a field value.

**Example**: Add "SE" prefix to Market field

```json
{
  "updates": [
    {
      "target": "Transaction.Market",
      "operation": "Prefix",
      "sources": ["Transaction.Market"],
      "prefix": "SE"
    }
  ]
}
```

**Result**: Market "UK" becomes "SEUK"

---

### 2. Suffix Operation

Adds a suffix to a field value.

**Example**: Add "_COMPLETE" suffix to Reference1

```json
{
  "updates": [
    {
      "target": "Transaction.Reference1",
      "operation": "Suffix",
      "sources": ["Transaction.Reference1"],
      "suffix": "_COMPLETE"
    }
  ]
}
```

**Result**: Reference1 "TEST" becomes "TEST_COMPLETE"

---

### 3. Assign Operation

Copies a value from one field to another. Particularly useful for copying Transaction fields to all TransactionLines.

**Example**: Copy Transaction.Reference4 to all lines

```json
{
  "updates": [
    {
      "target": "TransactionLines.Reference4",
      "operation": "Assign",
      "sources": ["Transaction.Reference4"]
    }
  ]
}
```

**Result**: Each TransactionLine.Reference4 gets the value from Transaction.Reference4

---

### 4. Concatenate Operation

Combines multiple field values with an optional separator.

**Example**: Combine Reference1 and Reference2

```json
{
  "updates": [
    {
      "target": "Transaction.Reference4",
      "operation": "Concatenate",
      "sources": ["Transaction.Reference1", "Transaction.Reference2"],
      "separator": "-"
    }
  ]
}
```

**Result**: If Reference1="ABC" and Reference2="123", then Reference4="ABC-123"

**Note**: Empty values are automatically excluded from concatenation.

---

### 5. SetValue Operation

Sets a static value to a field.

**Example**: Set Reference5 to "PROCESSED"

```json
{
  "updates": [
    {
      "target": "Transaction.Reference5",
      "operation": "SetValue",
      "value": "PROCESSED"
    }
  ]
}
```

**Result**: Reference5 becomes "PROCESSED"

---

## Target Syntax

### Transaction Fields
```json
"target": "Transaction.Market"
// OR simply:
"target": "Market"
```

### All Transaction Lines
```json
"target": "TransactionLines.Reference4"
// OR:
"target": "TransactionLine.Reference4"
```

## Complete Example: Multiple Operations

This example demonstrates using all three requested operations:

```json
{
  "updates": [
    {
      "target": "Transaction.Market",
      "operation": "Prefix",
      "sources": ["Transaction.Market"],
      "prefix": "SE",
      "comment": "1. Add prefix 'SE' to Market"
    },
    {
      "target": "Transaction.Reference4",
      "operation": "Concatenate",
      "sources": ["Transaction.Reference1", "Transaction.Reference2"],
      "separator": "-",
      "comment": "3. Concatenate Reference1 + Reference2"
    },
    {
      "target": "TransactionLines[*].Reference4",
      "operation": "Assign",
      "sources": ["Transaction.Reference4"],
      "comment": "2. Assign Transaction.Reference4 to all lines"
    }
  ]
}
```

**Execution Order**: Operations are applied in the order they appear in the array.

**Result**:
- Market "UK" → "SEUK"
- Transaction.Reference4 = Reference1 + "-" + Reference2 (e.g., "ABC-123")
- All TransactionLine.Reference4 fields = "ABC-123"

## Real-World Use Case

### Scenario: UK Market Processing Rule

**Business Rule**: For all UK market transactions:
1. Tag the market with "SE" prefix
2. Create a combined reference from parts
3. Propagate the reference to all lines

```csharp
var ukProcessingRule = new UpdateRule
{
    Name = "UK Market Processing",
    Description = "Processes UK transactions with market tagging and reference consolidation",
    RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
    UpdateJson = @"{
      ""updates"": [
        {
          ""target"": ""Market"",
          ""operation"": ""Prefix"",
          ""sources"": [""Market""],
          ""prefix"": ""SE""
        },
        {
          ""target"": ""Reference4"",
          ""operation"": ""Concatenate"",
          ""sources"": [""Reference1"", ""Reference2""],
          ""separator"": ""-""
        },
        {
          ""target"": ""TransactionLines[*].Reference4"",
          ""operation"": ""Assign"",
          ""sources"": [""Transaction.Reference4""]
        }
      ]
    }",
    Type = "Transaction",
    IsActive = true
};
```
