using api.Data;
using api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TransactionDb>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<TransactionService>();
builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/* app.MapPost("/transaction", async (Transaction transaction, TransactionDb db) =>
    {
        db.Transactions.Add(transaction);
        await db.SaveChangesAsync();
        return Results.Created("", transaction);
    });

app.MapGet("/transaction/{id}", async (int id, TransactionDb db) =>
    {
        var transaction = await db.Transactions.FindAsync(id);
        return transaction is null ? Results.NotFound() : Results.Ok(transaction);
    });

app.MapGet("/transaction", async (TransactionDb db) =>
    await db.Transactions.ToListAsync()
    );

app.MapPut("/transaction/{id}", async (int id, Transaction transaction, TransactionDb db) =>
    {
        var t = await db.Transactions.FindAsync(id);
        if (t is null) return Results.NotFound(id);
        t.Name = transaction.Name;
        t.Value = transaction.Value;
        t.Category = transaction.Category;
        t.Type = transaction.Type;
        await db.SaveChangesAsync();
        return Results.NoContent();
    });

app.MapDelete("/transaction/{id}", async (int id, TransactionDb db) =>
{
    if (await db.Transactions.FindAsync(id) is Transaction transaction)
    {
        db.Transactions.Remove(transaction);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }
    return Results.NotFound();
}); */

app.MapControllers();
app.Run();
