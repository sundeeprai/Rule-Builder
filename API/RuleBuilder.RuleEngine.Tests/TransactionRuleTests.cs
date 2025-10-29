using Microsoft.Extensions.DependencyInjection;
using RuleBuilder.Entities;
using RuleBuilder.RuleEngine.Dependencies;
using RuleBuilder.RuleEngine.Services;

namespace RuleBuilder.RuleEngine.Tests;

[TestClass]
public class TransactionRuleTests
{
    private IRuleEngine _ruleEngine = null!;
    private Rule _testRule = null!;

    [TestInitialize]
    public void Setup()
    {
        // Setup DI container
        var services = new ServiceCollection();
        services.AddRuleEngineDependencies();
        var serviceProvider = services.BuildServiceProvider();
        _ruleEngine = serviceProvider.GetRequiredService<IRuleEngine>();

        // Setup the rule with JSON logic
        _testRule = new Rule
        {
            Id = 1,
            Name = "UK ACCUK Transaction Rule",
            Description =
                "Validates UK market transactions with ACCUK account",
            RuleJson =
                @"{
  ""and"": [
    {
      ""=="" : [
        { ""var"": ""Market"" },
        ""UK""
      ]
    },
    {
      ""some"": [
        { ""var"": ""TransactionLines"" },
        {
          ""and"": [
            {
              ""=="" : [
                { ""var"": ""Account"" },
                ""ACCUK""
              ]
            },
            {
              ""=="" : [
                { ""var"": ""Reference3"" },
                ""9098""
              ]
            }
          ]
        }
      ]
    }
  ]
}",
            Type = "Transaction",
            IsActive = true,
            CreateAt = DateTime.UtcNow,
        };
    }

    [TestMethod]
    public async Task ApplyRule_ValidTransaction_WithDAC_ShouldPass()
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
                    Id = 1,
                    TransactionId = 1,
                    Account = "ACCUK",
                    Reference3 = "9098",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        // Act
        var result = await _ruleEngine.ApplyRuleAsync(transaction, _testRule);

        // Assert
        Assert.IsTrue(
            result.IsValid,
            "Transaction with Market=UK, Account=ACCUK, Reference3=9098"
        );
    }

    [TestMethod]
    public async Task ApplyRule_ValidTransaction_WithPAC_ShouldPass()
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
                    Id = 2,
                    TransactionId = 2,
                    Account = "ACCUK",
                    Reference3 = "9098",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        // Act
        var result = await _ruleEngine.ApplyRuleAsync(transaction, _testRule);

        // Assert
        Assert.IsTrue(
            result.IsValid,
            "Transaction with Market=UK, Account=ACCUK, Reference3=9098"
        );
    }

    [TestMethod]
    public async Task ApplyRule_InvalidMarket_ShouldFail()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 3,
            Market = "US",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>
            {
                new TransactionLine
                {
                    Id = 3,
                    TransactionId = 3,
                    Account = "ACCUK",
                    Reference3 = "9098",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        // Act
        var result = await _ruleEngine.ApplyRuleAsync(transaction, _testRule);

        // Assert
        Assert.IsFalse(result.IsValid, "Transaction with Market=US should fail");
    }

    [TestMethod]
    public async Task ApplyRule_InvalidAccount_ShouldFail()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 4,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>
            {
                new TransactionLine
                {
                    Id = 4,
                    TransactionId = 4,
                    Account = "ACCUS",
                    Reference3 = "9098",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        // Act
        var result = await _ruleEngine.ApplyRuleAsync(transaction, _testRule);

        // Assert
        Assert.IsFalse(result.IsValid, "Transaction with Account=ACCUS should fail");
    }

    [TestMethod]
    public async Task ApplyRule_InvalidReference3_ShouldFail()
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
                    Id = 5,
                    TransactionId = 5,
                    Account = "ACCUK",
                    Reference3 = "1234",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        // Act
        var result = await _ruleEngine.ApplyRuleAsync(transaction, _testRule);

        // Assert
        Assert.IsFalse(result.IsValid, "Transaction with Reference3=1234 should fail");
    }

    [TestMethod]
    public async Task ApplyRule_MultipleLines_OnlyOneMatching_ShouldPass()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 7,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>
            {
                new TransactionLine
                {
                    Id = 7,
                    TransactionId = 7,
                    Account = "ACCOTHER",
                    Reference3 = "1111",
                    CreateAt = DateTime.UtcNow,
                },
                new TransactionLine
                {
                    Id = 8,
                    TransactionId = 7,
                    Account = "ACCUK",
                    Reference3 = "9098",
                    CreateAt = DateTime.UtcNow,
                },
            },
        };

        // Act
        var result = await _ruleEngine.ApplyRuleAsync(transaction, _testRule);

        // Assert
        Assert.IsTrue(result.IsValid, "Transaction with at least one matching line should pass");
    }

    [TestMethod]
    public async Task ApplyRule_NoTransactionLines_ShouldFail()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 8,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = new List<TransactionLine>(),
        };

        // Act
        var result = await _ruleEngine.ApplyRuleAsync(transaction, _testRule);

        // Assert
        Assert.IsFalse(result.IsValid, "Transaction with no lines should fail");
    }

    [TestMethod]
    public async Task ApplyRule_NullTransactionLines_ShouldFail()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = 9,
            Market = "UK",
            TransactionType = "Sale",
            TransactionDate = DateTime.UtcNow,
            CreateAt = DateTime.UtcNow,
            TransactionLines = null!,
        };

        // Act
        var result = await _ruleEngine.ApplyRuleAsync(transaction, _testRule);

        // Assert
        Assert.IsFalse(result.IsValid, "Transaction with null lines should fail");
    }

    [TestMethod]
    public async Task ApplyRuleToList_MixedTransactions_ShouldReturnCorrectCounts()
    {
        // Arrange
        var transactions = new List<Transaction>
        {
            // Valid transaction
            new Transaction
            {
                Id = 10,
                Market = "UK",
                TransactionType = "Sale",
                TransactionDate = DateTime.UtcNow,
                CreateAt = DateTime.UtcNow,
                TransactionLines = new List<TransactionLine>
                {
                    new TransactionLine
                    {
                        Id = 10,
                        TransactionId = 10,
                        Account = "ACCUK",
                        Reference3 = "9098",
                        CreateAt = DateTime.UtcNow,
                    },
                },
            },
            // Invalid transaction (wrong market)
            new Transaction
            {
                Id = 11,
                Market = "US",
                TransactionType = "Sale",
                TransactionDate = DateTime.UtcNow,
                CreateAt = DateTime.UtcNow,
                TransactionLines = new List<TransactionLine>
                {
                    new TransactionLine
                    {
                        Id = 11,
                        TransactionId = 11,
                        Account = "ACCUK",
                        Reference3 = "9098",
                        CreateAt = DateTime.UtcNow,
                    },
                },
            },
            // Valid transaction
            new Transaction
            {
                Id = 12,
                Market = "UK",
                TransactionType = "Sale",
                TransactionDate = DateTime.UtcNow,
                CreateAt = DateTime.UtcNow,
                TransactionLines = new List<TransactionLine>
                {
                    new TransactionLine
                    {
                        Id = 12,
                        TransactionId = 12,
                        Account = "ACCUK",
                        Reference3 = "9098",
                        CreateAt = DateTime.UtcNow,
                    },
                },
            },
        };

        // Act
        var result = await _ruleEngine.ApplyRuleToListAsync(transactions, _testRule);

        // Assert
        Assert.AreEqual(3, result.TotalEntities, "Should have 3 total entities");
        Assert.AreEqual(2, result.ValidEntities, "Should have 2 valid entities");
        Assert.AreEqual(1, result.InvalidEntities, "Should have 1 invalid entity");
        Assert.AreEqual(3, result.Results.Count(), "Should have 3 results");
    }
}
