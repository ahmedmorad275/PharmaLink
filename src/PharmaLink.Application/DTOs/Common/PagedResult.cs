using System;

namespace PharmaLink.Application.DTOs.Common;

public class PagedResult<T>
{
  public List<T> Data { get; set; } = [];
  public int PageSize { get; set; } = 20;
  public int PageNumber { get; set; } = 1;
  public int TotalCount { get; set; }
  public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}
