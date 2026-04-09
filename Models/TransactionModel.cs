namespace api.Models;

public class TransactionModel
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int Value { get; set; }
    public required string Category { get; set; }
    public required string Type { get; set; }
}
