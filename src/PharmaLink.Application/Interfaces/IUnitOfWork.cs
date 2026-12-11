using System;

namespace PharmaLink.Application.Interfaces;

public interface IUnitOfWork
{
  Task<int> SaveChangesAsync(CancellationToken ct = default);
}
