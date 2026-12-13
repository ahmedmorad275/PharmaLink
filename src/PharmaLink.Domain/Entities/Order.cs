using PharmaLink.Domain.Entities.Common;
using PharmaLink.Domain.Enums;

namespace PharmaLink.Domain.Entities;

public class Order : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid BranchId { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ReservedUntil { get; set; }

    public string? PrescriptionPath { get; set; }
    public string? RejectionReason { get; set; }

    public User Customer { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
}
