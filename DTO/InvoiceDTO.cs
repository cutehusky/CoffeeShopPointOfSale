namespace DTO;

public class InvoiceDTO
{
    public Guid InvoiceId { get; set; } = Guid.NewGuid();
    public float ExpenseAmount { get; set; }
    public string? InvoiceDescription { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public ICollection<InvoiceDetailDTO>? InvoiceDetail { get; set; }
}

public class InvoiceDetailDTO
{
    public int No { get; set; }
    public string Name { get; set; } = "";
    
    public float ExpenseAmount { get; set; }
    public Guid? IngredientId { get; set; }
    public float Quantity { get; set; } = 0;
}
