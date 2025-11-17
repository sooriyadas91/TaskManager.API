using System.Linq.Expressions;
using System.Reflection;

namespace TaskManager.Infrastructure.Data;

public static class QueryableExtensions
{
    // Apply case-insensitive search across one or more string property paths (supports "Priority.Name")
    public static IQueryable<T> ApplySearch<T>(this IQueryable<T> source, string? search, params string[] propertyPaths)
    {
        if (string.IsNullOrWhiteSpace(search) || propertyPaths == null || propertyPaths.Length == 0)
            return source;

        var parameter = Expression.Parameter(typeof(T), "e");
        Expression? combined = null;
        var searchConst = Expression.Constant(search.Trim().ToLowerInvariant());
        var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Array.Empty<Type>())!;
        var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;

        foreach (var path in propertyPaths)
        {
            var member = BuildMemberAccess(parameter, path);
            if (member == null) continue;

            // coalesce nulls to empty string: (member ?? "")
            Expression memberAsString = member.Type == typeof(string)
                ? (Expression)Expression.Coalesce(member, Expression.Constant(string.Empty))
                : Expression.Call(member, typeof(object).GetMethod("ToString")!, Array.Empty<Expression>());

            // call ToLower() then Contains(search)
            var lowered = Expression.Call(memberAsString, toLowerMethod);
            var containsCall = Expression.Call(lowered, containsMethod, searchConst);

            combined = combined == null ? containsCall : Expression.OrElse(combined, containsCall);
        }

        if (combined == null)
            return source;

        var lambda = Expression.Lambda<Func<T, bool>>(combined, parameter);
        return source.Where(lambda);
    }

    // Apply sorting by a property path (supports nested properties like "Priority.Name")
    public static IQueryable<T> ApplySorting<T>(this IQueryable<T> source, string? sortField, bool descending = false, string defaultSort = "Created")
    {
        var field = string.IsNullOrWhiteSpace(sortField) ? defaultSort : sortField;
        var parameter = Expression.Parameter(typeof(T), "e");
        var member = BuildMemberAccess(parameter, field) ?? BuildMemberAccess(parameter, defaultSort);

        if (member == null)
            return source; // nothing to sort on

        var delegateType = typeof(Func<,>).MakeGenericType(typeof(T), member.Type);
        var lambda = Expression.Lambda(delegateType, member, parameter);

        var methodName = descending ? "OrderByDescending" : "OrderBy";
        var queryableType = typeof(Queryable);
        var method = queryableType.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(m => m.Name == methodName && m.GetParameters().Length == 2)
            .Single()
            .MakeGenericMethod(typeof(T), member.Type);

        var result = (IQueryable<T>)method.Invoke(null, new object[] { source, lambda })!;
        return result;
    }

    // Build MemberExpression from nested property path (e.g. "Priority.Name")
    private static Expression? BuildMemberAccess(Expression parameter, string propertyPath)
    {
        try
        {
            Expression current = parameter;
            foreach (var part in propertyPath.Split('.', StringSplitOptions.RemoveEmptyEntries))
            {
                // Support properties or fields
                var type = current.Type;
                var prop = type.GetProperty(part, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (prop != null)
                {
                    current = Expression.Property(current, prop);
                    continue;
                }

                var field = type.GetField(part, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (field != null)
                {
                    current = Expression.Field(current, field);
                    continue;
                }

                // not found
                return null;
            }

            return current;
        }
        catch
        {
            return null;
        }
    }
}