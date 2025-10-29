using Microsoft.Extensions.DependencyInjection;
using RuleBuilder.Entities;
using RuleBuilder.RuleEngine.Dependencies;
using RuleBuilder.RuleEngine.Services;

namespace RuleBuilder.RuleEngine.Tests;

[TestClass]
public class TransactionLineRuleTests
{
    private IRuleEngine _ruleEngine = null!;

    [TestInitialize]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddRuleEngineDependencies();
        var serviceProvider = services.BuildServiceProvider();
        _ruleEngine = serviceProvider.GetRequiredService<IRuleEngine>();
    }

    [TestMethod]
    public async Task ApplyRuleToTransactionLines_AllLinesPass_ShouldReturnAllValid()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 1,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>
            {
                new TransactionLine
                {
                    Id = 101,
                    TransactionId = 1,
                    Account = "ACCUK",
                    Reference3 = "9098",
                    CreateAt = DateTime.UtcNow,
                },
                new TransactionLine
                {
                    Id = 102,
                    TransactionId = 1,
                    Account = "ACCUK",
                    Reference3 = "9098",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        // Rule: Transaction.Market = UK AND Line.Account = ACCUK
        var rule = new Rule
        {
            Id = 1,
            Name = "UK ACCUK Line Validation",
            RuleJson =
                @"{
                ""and"": [
                    {
                        ""=="": [
                            { ""var"": ""Transaction.Market"" },
                            ""UK""
                        ]
                    },
                    {
                        ""=="": [
                            { ""var"": ""Line.Account"" },
                            ""ACCUK""
                        ]
                    }
                ]
            }",
            Type = "TransactionLine",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleToTransactionLinesAsync(transaction, rule);

        // Assert
        Assert.AreEqual(2, result.TotalEntities, "Should have 2 lines");
        Assert.AreEqual(2, result.ValidEntities, "Both lines should pass");
        Assert.AreEqual(0, result.InvalidEntities, "No lines should fail");
        Assert.IsTrue(result.AllValid, "All lines should be valid");

        foreach (var lineResult in result.Results)
        {
            Assert.IsTrue(lineResult.IsValid, $"Line {lineResult.LineId} should be valid");
            Assert.IsNotNull(lineResult.LineId, "LineId should be set");
            Assert.IsNotNull(lineResult.Entity, "Entity should be set");
        }
    }

    [TestMethod]
    public async Task ApplyRuleToTransactionLines_SomeLinesPass_ShouldReturnMixed()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 2,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>
            {
                new TransactionLine
                {
                    Id = 201,
                    TransactionId = 2,
                    Account = "ACCUK", // Valid
                    CreateAt = DateTime.UtcNow,
                },
                new TransactionLine
                {
                    Id = 202,
                    TransactionId = 2,
                    Account = "ACCUS", // Invalid
                    CreateAt = DateTime.UtcNow,
                },
                new TransactionLine
                {
                    Id = 203,
                    TransactionId = 2,
                    Account = "ACCUK", // Valid
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        var rule = new Rule
        {
            Id = 2,
            Name = "ACCUK Account Check",
            RuleJson =
                @"{
                ""=="": [
                    { ""var"": ""Line.Account"" },
                    ""ACCUK""
                ]
            }",
            Type = "TransactionLine",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleToTransactionLinesAsync(transaction, rule);

        // Assert
        Assert.AreEqual(3, result.TotalEntities, "Should have 3 lines");
        Assert.AreEqual(2, result.ValidEntities, "2 lines should pass");
        Assert.AreEqual(1, result.InvalidEntities, "1 line should fail");
        Assert.IsFalse(result.AllValid, "Not all lines should be valid");
        Assert.IsTrue(result.AnyValid, "Some lines should be valid");

        // Check specific lines
        var line201Result = result.Results.FirstOrDefault(r => r.LineId == 201);
        var line202Result = result.Results.FirstOrDefault(r => r.LineId == 202);
        var line203Result = result.Results.FirstOrDefault(r => r.LineId == 203);

        Assert.IsNotNull(line201Result);
        Assert.IsTrue(line201Result.IsValid, "Line 201 should pass");

        Assert.IsNotNull(line202Result);
        Assert.IsFalse(line202Result.IsValid, "Line 202 should fail");

        Assert.IsNotNull(line203Result);
        Assert.IsTrue(line203Result.IsValid, "Line 203 should pass");
    }

    [TestMethod]
    public async Task ApplyRuleToTransactionLines_AccessTransactionProperties_ShouldWork()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 3,
            Market = "UK",
            Reference1 = "TXN-UK-001",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>
            {
                new TransactionLine
                {
                    Id = 301,
                    TransactionId = 3,
                    Account = "ACCUK",
                    CreateAt = DateTime.UtcNow,
                },
                new TransactionLine
                {
                    Id = 302,
                    TransactionId = 3,
                    Account = "ACCUS",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        // Rule: Check if transaction market matches the account prefix
        var rule = new Rule
        {
            Id = 3,
            Name = "Market-Account Matching",
            RuleJson =
                @"{
                ""and"": [
                    {
                        ""=="": [
                            { ""var"": ""Transaction.Market"" },
                            ""UK""
                        ]
                    },
                    {
                        ""in"": [
                            ""UK"",
                            { ""var"": ""Line.Account"" }
                        ]
                    }
                ]
            }",
            Type = "TransactionLine",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleToTransactionLinesAsync(transaction, rule);

        // Assert
        Assert.AreEqual(2, result.TotalEntities);
        Assert.AreEqual(1, result.ValidEntities, "Only ACCUK line should pass");
        Assert.AreEqual(1, result.InvalidEntities, "ACCUS line should fail");
    }

    [TestMethod]
    public async Task ApplyRuleToTransactionLines_NoLines_ShouldReturnEmptyResult()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 4,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>(),
        };

        var rule = new Rule
        {
            Id = 4,
            Name = "Any Rule",
            RuleJson = @"{ ""=="": [ { ""var"": ""Line.Account"" }, ""ACCUK"" ] }",
            Type = "TransactionLine",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleToTransactionLinesAsync(transaction, rule);

        // Assert
        Assert.AreEqual(0, result.TotalEntities);
        Assert.AreEqual(0, result.ValidEntities);
        Assert.AreEqual(0, result.InvalidEntities);
        Assert.IsFalse(result.Results.Any());
    }

    [TestMethod]
    public async Task ApplyRuleToTransactionLines_ComplexRule_ShouldEvaluateCorrectly()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 5,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>
            {
                new TransactionLine
                {
                    Id = 501,
                    TransactionId = 5,
                    Account = "ACCUK",
                    Reference3 = "9098",
                    CreateAt = DateTime.UtcNow,
                },
                new TransactionLine
                {
                    Id = 502,
                    TransactionId = 5,
                    Account = "ACCUK",
                    Reference3 = "9098",
                    CreateAt = DateTime.UtcNow,
                },
                new TransactionLine
                {
                    Id = 503,
                    TransactionId = 5,
                    Account = "ACCUK",
                    Reference3 = "1234", // Wrong reference
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        // Complex rule checking multiple conditions
        var rule = new Rule
        {
            Id = 5,
            Name = "Complex Line Validation",
            RuleJson =
                @"{
                ""and"": [
                    {
                        ""=="": [
                            { ""var"": ""Transaction.Market"" },
                            ""UK""
                        ]
                    },
                    {
                        ""=="": [
                            { ""var"": ""Line.Account"" },
                            ""ACCUK""
                        ]
                    },
                    {
                        ""=="": [
                            { ""var"": ""Line.Reference3"" },
                            ""9098""
                        ]
                    }
                ]
            }",
            Type = "TransactionLine",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleToTransactionLinesAsync(transaction, rule);

        // Assert
        Assert.AreEqual(3, result.TotalEntities);
        Assert.AreEqual(2, result.ValidEntities, "Line 501/502 should pass all conditions");
        Assert.AreEqual(1, result.InvalidEntities);

        var line501 = result.Results.First(r => r.LineId == 501);
        Assert.IsTrue(line501.IsValid, "Line 501 meets all criteria");

        var line502 = result.Results.First(r => r.LineId == 502);
        Assert.IsTrue(line502.IsValid, "Line 502 meets all criteria");

        var line503 = result.Results.First(r => r.LineId == 503);
        Assert.IsFalse(line503.IsValid, "Line 503 has wrong reference");
    }
}
