using Microsoft.AspNetCore.Mvc;
using RuleBuilder.Entities;
using RuleBuilder.Repositories;

namespace RuleBuilder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionsController(
        ITransactionRepository transactionRepository
    )
    {
        _transactionRepository = transactionRepository;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Transaction>), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetTransactions()
    {
        var transactions = await _transactionRepository.GetAllAsync();

        return Ok(transactions.Select(t => new Transaction
        {
            Id = t.Id,
            Market = t.Market,
            TransactionType = t.TransactionType,
            TransactionDate = t.TransactionDate,
            Reference1 = t.Reference1,
            Reference2 = t.Reference2,
            Reference3 = t.Reference3,
            Reference4 = t.Reference4,
            Reference5 = t.Reference5,
            CreateAt = t.CreateAt,
            UpdateAt = t.UpdateAt
        }));
    }
}
