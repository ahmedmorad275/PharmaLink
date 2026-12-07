
using PharmaLink.Domain.Entities.Common;

namespace PharmaLink.Domain.Entities;

public class Batch : BaseEntity
{
    public int BatchNumber { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public int Quantity { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public Guid DrugId { get; set; }
    public Guid BranchId { get; set; }

    public Drug Drug { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
}
