using Microsoft.EntityFrameworkCore;

class TransactionDb : DbContext
{
    public TransactionDb(DbContextOptions<TransactionDb> options)
      : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();
}
