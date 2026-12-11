using System;
using PharmaLink.Application.Interfaces;
using PharmaLink.Infrastructure.Persistence;

namespace PharmaLink.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
  private readonly PharmaLinkDb _db;

  public UnitOfWork(PharmaLinkDb db)
  {
    _db = db;
  }

  public async Task<int> SaveChangesAsync(CancellationToken ct = default)
  {
    return await _db.SaveChangesAsync(ct);
  }
}
