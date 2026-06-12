using System.Linq.Expressions;
using Api.Filters;
using Shared.Entities;

namespace Api.QueryExtensions;

public static class UserExtensions
{
    public static IQueryable<UserEntity> ApplyFilters(
        this IQueryable<UserEntity> query,
        ClientFilter? filters)
    {
        if (filters is null) return query;

        return query
            .WhereIf(filters.FirstName is not null, u => u.FirstName.Contains(filters.FirstName!))
            .WhereIf(filters.LastName  is not null, u => u.LastName.Contains(filters.LastName!))
            .WhereIf(filters.Email     is not null, u => u.Email == filters.Email!)
            .WhereIf(filters.RFC       is not null, u => u.RFC   == filters.RFC!);
    }

    private static IQueryable<T> WhereIf<T>(
        this IQueryable<T> query,
        bool condition,
        Expression<Func<T, bool>> predicate) =>
        condition ? query.Where(predicate) : query;
}