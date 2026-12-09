using System;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Application.Interfaces;

public interface IUserRepositry
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByUserNameAsync(string userName, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);

}
