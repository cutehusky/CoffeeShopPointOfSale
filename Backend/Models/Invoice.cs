using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public class Invoice: ITimestampedEntity
{
    [Key]
    public Guid InvoiceId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string? InvoiceDescription { get; set; }
    public float ExpenseAmount { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public ICollection<InvoiceDetail> InvoiceDetail { get; set; } = new List<InvoiceDetail>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

[PrimaryKey(nameof(InvoiceId), nameof(No))]
public class InvoiceDetail
{
    public Guid InvoiceId { get; set; }
    public int No { get; set; }
    public string Name { get; set; } = "";
    public float Tax { get; set; } = 0;
    public float ExpenseAmount { get; set; } = 0;
    
    public float Quantity { get; set; } = 0;
    public Guid? IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
}
