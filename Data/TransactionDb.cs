using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public class TransactionDb : DbContext
{
    public TransactionDb(DbContextOptions<TransactionDb> options)
        : base(options) { }

    public DbSet<TransactionModel> Transactions => Set<TransactionModel>();
}
