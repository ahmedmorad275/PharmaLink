using PharmaLink.Domain.Entities.Common;
using PharmaLink.Domain.Enums;

namespace PharmaLink.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public UserRole Role { get; set; }
    public Guid? BranchId { get; set; }
    public bool IsActive { get; set; }

    public Branch Branch { get; set; } = null!;
}
