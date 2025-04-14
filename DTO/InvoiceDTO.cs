namespace DTO;

public class InvoiceDTO
{
    public Guid InvoiceId { get; set; } = Guid.NewGuid();
    public string? Name { get; set; } = "";
    public string? InvoiceDescription { get; set; }
    /// <summary>
    /// Readonly in client, compute in backend
    /// </summary>
    public float? ExpenseAmount { get; set; }
    public DateTime? Timestamp { get; set; }
    public ICollection<InvoiceDetailDTO>? InvoiceDetail { get; set; }
}

public class InvoiceDetailDTO
{
    public int No { get; set; }
    public string Name { get; set; } = "";
    public float? Tax { get; set; } = 0;
    /// <summary>
    /// Not included tax, single item price
    /// </summary>
    public float ExpenseAmount { get; set; }
    /// <summary>
    /// Used to set
    /// </summary>
    public Guid? IngredientId { get; set; }
    
    public IngredientDTO? Ingredient { get; set; }
    
    public float Quantity { get; set; } = 0;
}
