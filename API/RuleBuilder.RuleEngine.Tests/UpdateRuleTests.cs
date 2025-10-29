using Microsoft.Extensions.DependencyInjection;
using RuleBuilder.Entities;
using RuleBuilder.RuleEngine.Dependencies;
using RuleBuilder.RuleEngine.Services;

namespace RuleBuilder.RuleEngine.Tests;

[TestClass]
public class UpdateRuleTests
{
    private IRuleEngine _ruleEngine = null!;

    [TestInitialize]
    public void Setup()
    {
        // Setup DI container
        var services = new ServiceCollection();
        services.AddRuleEngineDependencies();
        var serviceProvider = services.BuildServiceProvider();
        _ruleEngine = serviceProvider.GetRequiredService<IRuleEngine>();
    }

    [TestMethod]
    public async Task ApplyUpdateRule_PrefixOperation_ShouldAddPrefix()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 1,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>(),
        };

        var updateRule = new Rule
        {
            Id = 1,
            Name = "Add SE Prefix to Market",
            Description = "Adds SE prefix to Market field",
            RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
            UpdateJson =
                @"{
                ""updates"": [
                    {
                        ""target"": ""Transaction.Market"",
                        ""operation"": ""Prefix"",
                        ""sources"": [""Transaction.Market""],
                        ""value"": ""SE""
                    }
                ]
            }",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);

        // Assert
        Assert.IsTrue(result.IsValid, "Update should be successful");
        Assert.AreEqual("SEUK", result.Entity?.Market, "Market should have SE prefix");
    }

    [TestMethod]
    public async Task ApplyUpdateRule_AssignOperation_ShouldCopyToAllLines()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 2,
            Market = "UK",
            Reference4 = "TXN-REF-123",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>
            {
                new TransactionLine
                {
                    Id = 1,
                    TransactionId = 2,
                    Account = "SLSUK",
                    CreateAt = DateTime.UtcNow,
                },
                new TransactionLine
                {
                    Id = 2,
                    TransactionId = 2,
                    Account = "SLSUK",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        var updateRule = new Rule
        {
            Id = 2,
            Name = "Copy Transaction Reference4 to Lines",
            Description = "Assigns Transaction.Reference4 to all line Reference4 fields",
            RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
            UpdateJson =
                @"{
                ""updates"": [
                    {
                        ""target"": ""TransactionLines.Reference4"",
                        ""operation"": ""Assign"",
                        ""sources"": [""Transaction.Reference4""]
                    }
                ]
            }",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);

        // Assert
        Assert.IsTrue(result.IsValid, "Update should be successful");
        Assert.IsNotNull(result.Entity?.TransactionLines);
        foreach (var line in result.Entity.TransactionLines)
        {
            Assert.AreEqual(
                "TXN-REF-123",
                line.Reference4,
                "Each line should have Transaction.Reference4 value"
            );
        }
    }

    [TestMethod]
    public async Task ApplyUpdateRule_ConcatenateOperation_ShouldCombineValues()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 3,
            Market = "UK",
            Reference1 = "ABC",
            Reference2 = "123",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>(),
        };

        var updateRule = new Rule
        {
            Id = 3,
            Name = "Concatenate References",
            Description = "Combines Reference1 and Reference2 into Reference4",
            RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
            UpdateJson =
                @"{
                ""updates"": [
                    {
                        ""target"": ""Transaction.Reference4"",
                        ""operation"": ""Concatenate"",
                        ""sources"": [""Transaction.Reference1"", ""Transaction.Reference2""],
                        ""value"": """"
                    }
                ]
            }",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);

        // Assert
        Assert.IsTrue(result.IsValid, "Update should be successful");
        Assert.AreEqual(
            "ABC123",
            result.Entity?.Reference4,
            "Reference4 should be concatenation of Reference1 and Reference2"
        );
    }

    [TestMethod]
    public async Task ApplyUpdateRule_ConcatenateWithSeparator_ShouldUseSeparator()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 4,
            Market = "UK",
            Reference1 = "ABC",
            Reference2 = "123",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>(),
        };

        var updateRule = new Rule
        {
            Id = 4,
            Name = "Concatenate with Dash",
            Description = "Combines Reference1 and Reference2 with dash separator",
            RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
            UpdateJson =
                @"{
                ""updates"": [
                    {
                        ""target"": ""Transaction.Reference4"",
                        ""operation"": ""Concatenate"",
                        ""sources"": [""Transaction.Reference1"", ""Transaction.Reference2""],
                        ""value"": ""-""
                    }
                ]
            }",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);

        // Assert
        Assert.IsTrue(result.IsValid, "Update should be successful");
        Assert.AreEqual(
            "ABC-123",
            result.Entity?.Reference4,
            "Reference4 should have dash separator"
        );
    }

    [TestMethod]
    public async Task ApplyUpdateRule_MultipleOperations_ShouldApplyAll()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 5,
            Market = "UK",
            Reference1 = "ABC",
            Reference2 = "123",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>
            {
                new TransactionLine
                {
                    Id = 3,
                    TransactionId = 5,
                    Account = "SLSUK",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        var updateRule = new Rule
        {
            Id = 5,
            Name = "Multiple Operations",
            Description = "Applies multiple operations in sequence",
            RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
            UpdateJson =
                @"{
                ""updates"": [
                    {
                        ""target"": ""Transaction.Market"",
                        ""operation"": ""Prefix"",
                        ""sources"": [""Transaction.Market""],
                        ""value"": ""SE""
                    },
                    {
                        ""target"": ""Transaction.Reference4"",
                        ""operation"": ""Concatenate"",
                        ""sources"": [""Transaction.Reference1"", ""Transaction.Reference2""],
                        ""value"": ""-""
                    },
                    {
                        ""target"": ""TransactionLines.Reference4"",
                        ""operation"": ""Assign"",
                        ""sources"": [""Transaction.Reference4""]
                    }
                ]
            }",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);

        // Assert
        Assert.IsTrue(result.IsValid, "Update should be successful");
        Assert.AreEqual("SEUK", result.Entity?.Market, "Market should have SE prefix");
        Assert.AreEqual(
            "ABC-123",
            result.Entity?.Reference4,
            "Transaction Reference4 should be concatenated"
        );
        Assert.IsNotNull(result.Entity?.TransactionLines);
        foreach (var line in result.Entity.TransactionLines)
        {
            Assert.AreEqual(
                "ABC-123",
                line.Reference4,
                "Line Reference4 should match Transaction Reference4"
            );
        }
    }

    [TestMethod]
    public async Task ApplyUpdateRule_SetValueOperation_ShouldSetStaticValue()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 6,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>(),
        };

        var updateRule = new Rule
        {
            Id = 6,
            Name = "Set Static Value",
            Description = "Sets a static value to Reference5",
            RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
            UpdateJson =
                @"{
                ""updates"": [
                    {
                        ""target"": ""Transaction.Reference5"",
                        ""operation"": ""SetValue"",
                        ""value"": ""PROCESSED""
                    }
                ]
            }",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);

        // Assert
        Assert.IsTrue(result.IsValid, "Update should be successful");
        Assert.AreEqual(
            "PROCESSED",
            result.Entity?.Reference5,
            "Reference5 should be set to PROCESSED"
        );
    }

    [TestMethod]
    public async Task ApplyUpdateRule_SuffixOperation_ShouldAddSuffix()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 7,
            Market = "UK",
            Reference1 = "TEST",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>(),
        };

        var updateRule = new Rule
        {
            Id = 7,
            Name = "Add Suffix",
            Description = "Adds suffix to Reference1",
            RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
            UpdateJson =
                @"{
                ""updates"": [
                    {
                        ""target"": ""Transaction.Reference1"",
                        ""operation"": ""Suffix"",
                        ""sources"": [""Transaction.Reference1""],
                        ""value"": ""_COMPLETE""
                    }
                ]
            }",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);

        // Assert
        Assert.IsTrue(result.IsValid, "Update should be successful");
        Assert.AreEqual(
            "TEST_COMPLETE",
            result.Entity?.Reference1,
            "Reference1 should have suffix"
        );
    }

    [TestMethod]
    public async Task ApplyUpdateRule_RuleConditionFails_ShouldNotApplyUpdates()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 8,
            Market = "US", // Different market - rule condition will fail
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>(),
        };

        var updateRule = new Rule
        {
            Id = 8,
            Name = "UK Only Rule",
            Description = "Should only apply to UK market",
            RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
            UpdateJson =
                @"{
                ""updates"": [
                    {
                        ""target"": ""Transaction.Reference5"",
                        ""operation"": ""SetValue"",
                        ""value"": ""PROCESSED""
                    }
                ]
            }",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);

        // Assert
        Assert.IsFalse(result.IsValid, "Rule condition should fail");
        Assert.IsNull(result.Entity?.Reference5, "Reference5 should not be updated");
    }

    [TestMethod]
    public async Task ApplyUpdateRule_EmptySourceValue_ShouldHandleGracefully()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 9,
            Market = "UK",
            Reference1 = "", // Empty source
            Reference2 = "123",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>(),
        };

        var updateRule = new Rule
        {
            Id = 9,
            Name = "Concatenate with Empty Source",
            Description = "Should handle empty source values",
            RuleJson = @"{ ""=="": [{ ""var"": ""Market"" }, ""UK""] }",
            UpdateJson =
                @"{
                ""updates"": [
                    {
                        ""target"": ""Transaction.Reference4"",
                        ""operation"": ""Concatenate"",
                        ""sources"": [""Transaction.Reference1"", ""Transaction.Reference2""],
                        ""value"": ""-""
                    }
                ]
            }",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleResult(transaction, updateRule);

        // Assert
        Assert.IsTrue(result.IsValid, "Update should be successful");
        Assert.AreEqual("123", result.Entity?.Reference4, "Should only include non-empty values");
    }
}
