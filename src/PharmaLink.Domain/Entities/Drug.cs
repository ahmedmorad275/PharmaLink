using PharmaLink.Domain.Entities.Common;

namespace PharmaLink.Domain.Entities;

public class Drug : BaseEntity
{
    public string TradeName { get; set; } = default!;
    public string GenericName { get; set; } = default!;
    public string CompanyName { get; set; } = default!;
    public decimal Price { get; set; }
    public int ReorderLevel { get; set; }
    public bool RequiresPrescription { get; set; }
    public bool IsDeleted { get; set; }

    public List<Batch> Batches { get; set; } = [];
}