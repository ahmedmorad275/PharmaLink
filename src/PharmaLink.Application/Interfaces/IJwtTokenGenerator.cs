using System;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Application.Interfaces;

public interface IJwtTokenGenerator
{
    (string token, DateTime expiry) GenerateToken(User user);
}
