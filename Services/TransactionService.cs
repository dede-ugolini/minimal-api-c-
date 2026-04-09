namespace api.Services;

using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

public class TransactionService
{
    private readonly TransactionDb _db;

    public TransactionService(TransactionDb db)
    {
        _db = db;
    }

    public async Task<List<TransactionModel>> GetAll()
    {
        return await _db.Transactions.ToListAsync();
    }

    public async Task<TransactionModel?> GetById(int id)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        return transaction;
    }

    public async Task<TransactionModel> Create(TransactionModel transaction)
    {
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync();
        return transaction;
    }

    public async Task<Boolean> Delete(int id)
    {
        var transaction = await _db.Transactions.FindAsync(id);
        if (transaction is not null)
        {
            _db.Remove(transaction);
            await _db.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<TransactionModel> Update(int id, TransactionModel transaction)
    {
        var t = await _db.Transactions.FindAsync(id);
        if (t is null)
            return null;
        t.Name = transaction.Name;
        t.Value = transaction.Value;
        t.Category = transaction.Category;
        t.Type = transaction.Type;
        await _db.SaveChangesAsync();
        return transaction;
    }
}
