using System;
using Microsoft.EntityFrameworkCore;
using PharmaLink.Application.Interfaces;
using PharmaLink.Domain.Entities;
using PharmaLink.Infrastructure.Data;

namespace PharmaLink.Infrastructure.Repositories;

public class UserRepositry : IUserRepositry
{
    private readonly PharmaLinkDb _db;

    public UserRepositry(PharmaLinkDb db)
    {
        _db = db;
    }

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        await _db.Users.AddAsync(user, ct);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<User?> GetByUserNameAsync(string userName, CancellationToken ct = default)
    {
        return await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName, ct);
    }
}
