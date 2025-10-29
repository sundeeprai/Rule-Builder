using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using RuleBuilder.API.Models;
using RuleBuilder.Entities;
using RuleBuilder.Models;
using RuleBuilder.Repositories;
using RuleBuilder.RuleEngine.Models;
using RuleBuilder.RuleEngine.Services;
using RuleBuilder.Services;
using RuleBuilder.Services.Models;

namespace RuleBuilder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RulesController : ControllerBase
{
    private readonly IRuleRepository _ruleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRuleEngine _ruleEngine;
    private readonly IRuleBuilderService _ruleBuilderService;

    private readonly IQueryBuilderFieldService _queryBuilderFieldService;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public RulesController(
        IRuleRepository ruleRepository,
        IUnitOfWork unitOfWork,
        IQueryBuilderFieldService queryBuilderFieldService,
        IRuleEngine ruleEngine,
        IRuleBuilderService ruleBuilderService
    )
    {
        _ruleRepository = ruleRepository;
        _unitOfWork = unitOfWork;
        _queryBuilderFieldService = queryBuilderFieldService;

        _ruleEngine = ruleEngine;
        _ruleBuilderService = ruleBuilderService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Rule>), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetRules()
    {
        var rules = await _ruleRepository.GetAllAsync();
        return Ok(rules);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Rule), StatusCodes.Status200OK)]
    public async Task<ActionResult<Rule>> GetRule(int id)
    {
        var rule = await _ruleRepository.GetByIdAsync(id);
        if (rule == null)
        {
            return NotFound();
        }
        return Ok(rule);
    }


    [HttpPost]
    [ProducesResponseType(typeof(Rule), StatusCodes.Status200OK)]
    public async Task<ActionResult<Rule>> CreateRule(CreateRuleRequest request)
    {
        var updateJson = request.Updates != null && request.Updates.Count > 0
            ? JsonSerializer.Serialize(new { updates = request.Updates }, JsonOptions)
            : null;

        var rule = new Rule
        {
            Name = request.Name,
            Description = request.Description,
            RuleJson = request.RuleJson,
            UpdateJson = updateJson,
            Type = request.Type,
            IsActive = request.IsActive,
            CreateAt = DateTime.UtcNow
        };

        var createdRule = await _ruleRepository.AddAsync(rule);
        await _unitOfWork.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRule), new { id = createdRule.Id }, createdRule);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Rule), StatusCodes.Status200OK)]
    public async Task<ActionResult<Rule>> UpdateRule(int id, CreateRuleRequest request)
    {
        var existingRule = await _ruleRepository.GetByIdAsync(id);

        if (existingRule == null)
        {
            return NotFound();
        }

        var updateJson = request.Updates != null && request.Updates.Count > 0
            ? JsonSerializer.Serialize(new { updates = request.Updates }, JsonOptions)
            : null;

        existingRule.Name = request.Name;
        existingRule.Description = request.Description;
        existingRule.RuleJson = request.RuleJson;
        existingRule.UpdateJson = updateJson;
        existingRule.Type = request.Type;
        existingRule.IsActive = request.IsActive;
        existingRule.UpdateAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
        return Ok(existingRule);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRule(int id)
    {
        var rule = await _ruleRepository.GetByIdAsync(id);
        if (rule == null)
        {
            return NotFound();
        }

        await _ruleRepository.RemoveByIdAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }


    [HttpGet("get-fields")]
    [ProducesResponseType(typeof(List<RuleBuilderField>), StatusCodes.Status200OK)]
    public IActionResult GetFields()
    {
        var fields = _queryBuilderFieldService.GetTransactionFields();
        return Ok(fields);
    }

    [HttpPost("ApplyRule")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ApplyRule([FromBody] ApplyRuleRequest request)
    {
        var rule = await _ruleBuilderService.GetRuleAsync(request.RuleId);
        if (rule == null)
        {
            return NotFound();
        }

        var transactions = await _ruleBuilderService.GetTransactions();
        if (!transactions.Any())
        {
            await _ruleBuilderService.AddTransactions(GetTransactions());
            transactions = await _ruleBuilderService.GetTransactions();
        }

        var resultItems = new List<UpdateRulesExecutionResult>();
        var modifiedTransactions = new List<Transaction>();

        if (!string.IsNullOrEmpty(rule.UpdateJson))
        {
            foreach (var transaction in transactions)
            {
                var result = await _ruleEngine.ApplyRuleResult(transaction, rule);

                if (result.Entity != null)
                {
                    modifiedTransactions.Add(result.Entity);

                    resultItems.Add(
                        new UpdateRulesExecutionResult()
                        {
                            EntityId = result.Entity.Id,
                            RuleId = request.RuleId,
                            TypeName = typeof(Transaction).Name,
                            OutcomeCode = result.OutcomeCode == RuleOutcomeCode.Passed
                                ? OutcomeCode.Passed
                                : OutcomeCode.Failed,
                        }
                    );
                }
            }
            if (modifiedTransactions.Any())
            {
                await _unitOfWork.SaveChangesAsync();
            }
        }
        else
        {
            var applyRuleResult = await _ruleEngine.ApplyRuleToListAsync(transactions, rule);

            foreach (var ruleResult in applyRuleResult.Results)
            {
                if (ruleResult.Entity != null)
                {
                    resultItems.Add(
                        new UpdateRulesExecutionResult()
                        {
                            EntityId = ruleResult.Entity.Id,
                            RuleId = request.RuleId,
                            TypeName = typeof(Transaction).Name,
                            OutcomeCode = ruleResult.OutcomeCode == RuleOutcomeCode.Passed
                                ? OutcomeCode.Passed
                                : OutcomeCode.Failed,
                        }
                    );
                }
            }
        }

        await _ruleBuilderService.UpdateTransactions(resultItems);
        return Ok();
    }

    [HttpPost("ResetTransactions")]
    public async Task<ActionResult> ResetTransactions()
    {
        var transactions = GetTransactions();
        await _ruleBuilderService.ResetTransactions(transactions);
        return Ok();
    }

    private static List<Transaction> GetTransactions()
    {
        var transactions = new List<Transaction>();
        for (int i = 0; i < 50; i++)
        {
            var transaction = new Transaction
            {
                TransactionDate = DateTime.UtcNow.AddDays(-30),
                TransactionLines = [],
                CreateAt = DateTime.UtcNow,
                Reference1 = string.Empty,
                Reference2 = string.Empty,
                Reference3 = string.Empty,
                Reference4 = string.Empty,
                Reference5 = string.Empty,
            };

            if (i < 10)
            {
                transaction.Market = "UK";
                transaction.TransactionType = "SETI";
            }
            else if (i < 20)
            {
                transaction.Market = "Sweden";
                transaction.TransactionType = "UKTI";
            }
            else if (i < 30)
            {
                transaction.Market = "Germany";
                transaction.TransactionType = "DETI";
            }
            else if (i < 40)
            {
                transaction.Market = "US";
                transaction.TransactionType = "DTI";
            }
            else
            {
                transaction.Market = "India";
                transaction.TransactionType = "PTI";
            }
            transaction.TransactionLines.Add(GetTransactionLine(transaction));
            transactions.Add(transaction);
        }
        return transactions;
    }

    private static TransactionLine GetTransactionLine(Transaction transaction)
    {
        string account = string.Empty;
        switch (transaction.Market)
        {
            case "Sweden":
                account = "SE45093";
                break;
            case "UK":
                account = "UK09293";
                break;
            case "Germany":
                account = "DE87586";
                break;
            case "US":
                account = "US81211";
                break;
            case "India":
                account = "IN230998";
                break;
        }
        return new TransactionLine
        {
            Account = account,
            Transaction = transaction,
            CreateAt = DateTime.UtcNow,
            Reference1 = string.Empty,
            Reference2 = string.Empty,
            Reference3 = string.Empty,
            Reference4 = string.Empty,
            Reference5 = string.Empty,
        };
    }
}
