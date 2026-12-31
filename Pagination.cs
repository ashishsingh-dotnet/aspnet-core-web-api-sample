// Pagination.cs
// Original sample code: safe paging for list endpoints.
// Usage: GET /api/products?page=2&pageSize=20
//   var result = _db.Products.AsNoTracking()
//       .OrderBy(p => p.Id)
//       .ToPagedResult(paging);
// Note: in a real EF Core project, prefer an async version using
// CountAsync() / ToListAsync() so the database call does not block.

using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductApi.Common;

/// <summary>
/// Paging options bound from the query string. Values are clamped so a
/// client can never request page 0 or an unbounded page size.
/// </summary>
public sealed class PaginationParams
{
    private const int MaxPageSize = 100;
    private int _page = 1;
    private int _pageSize = 20;

    public int Page
    {
        get => _page;
        set => _page = Math.Max(1, value);
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }

    public int Skip => (Page - 1) * PageSize;
}

/// <summary>One page of results plus the metadata a UI needs for a pager.</summary>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages =>
        TotalCount == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}

public static class PaginationExtensions
{
    public static PagedResult<T> ToPagedResult<T>(
        this IQueryable<T> query, PaginationParams paging)
    {
        var totalCount = query.Count();
        var items = query.Skip(paging.Skip).Take(paging.PageSize).ToList();
        return new PagedResult<T>(items, paging.Page, paging.PageSize, totalCount);
    }
}
