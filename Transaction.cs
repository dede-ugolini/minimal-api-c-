public class Transaction
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int Value { get; set; }
    public required string Category { get; set; }
    public required string Type { get; set; }
}
