using Microsoft.AspNetCore.Mvc;
using RuleBuilder.Entities;
using RuleBuilder.Repositories;

namespace RuleBuilder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionLinesController : ControllerBase
{
    private readonly ITransactionLineRepository _transactionLineRepository;

    public TransactionLinesController(
        ITransactionLineRepository transactionLineRepository
    )
    {
        _transactionLineRepository = transactionLineRepository;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TransactionLine>), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetTransactionLines()
    {
        var transactionLines = await _transactionLineRepository.GetAllAsync();
        return Ok(transactionLines);
    }
}
