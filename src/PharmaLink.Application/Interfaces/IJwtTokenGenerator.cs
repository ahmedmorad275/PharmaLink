using System;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
