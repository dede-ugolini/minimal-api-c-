namespace api.Controllers;

using api.Models;
using api.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class TransactionController : ControllerBase
{
    private readonly TransactionService _service;

    public TransactionController(TransactionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<TransactionModel>>> GetAll()
    {
        var transactions = await _service.GetAll();
        return transactions;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TransactionModel>> GetById(int id)
    {
        var transaction = await _service.GetById(id);
        return transaction is not null ? Ok(transaction) : NotFound("ID não encontrado!");
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var success = await _service.Delete(id);
        return success ? Ok() : NotFound();
    }
}
