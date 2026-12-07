
using PharmaLink.Domain.Entities.Common;

namespace PharmaLink.Domain.Entities;

public class Sale : BaseEntity
{
    public Guid BranchId { get; set; }
    public Guid PharmacistId { get; set; }
    public decimal Total { get; set; }
    public string IdempotencyKey { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Branch Branch { get; set; } = null!;
    public User Pharmacist { get; set; } = null!;
    public List<SaleItem> Items { get; set; } = [];
}
