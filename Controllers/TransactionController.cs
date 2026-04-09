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

    [HttpPost]
    public async Task<ActionResult> Create(TransactionModel transaction)
    {
        await _service.Create(transaction);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var success = await _service.Delete(id);
        return success ? Ok() : NotFound();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, TransactionModel transaction)
    {
        var t = await _service.Update(id, transaction);
        return t is not null ? Ok() : NotFound("ID not found");
    }
}
