using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace WorklogManagement.Data;

public partial record Page<TData>
{
    private static readonly ParsingConfig _config = new()
    {
        DisallowNewKeyword = true,
        RestrictOrderByToPropertyOrField = true,
        UseParameterizedNamesInDynamicQuery = true,
    };

    public required string SortBy { get; init; }

    public required int PageSize { get; init; }

    public required int PageIndex { get; init; }

    public required int TotalPages { get; init; }

    public required int TotalItems { get; init; }

    public required IEnumerable<TData> Items { get; init; }

    public static Page<TData> Empty => new()
    {
        SortBy = string.Empty,
        PageSize = 0,
        PageIndex = 0,
        TotalPages = 0,
        TotalItems = 0,
        Items = []
    };

    internal static async Task<Page<TData>> ReadAsync(
        IQueryable<TData> items,
        string sortBy,
        int pageSize,
        int pageIndex,
        string? filter,
        IReadOnlyDictionary<string, string>? aliases = null,
        CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(filter))
        {
            items = items.Where(_config, Translate(filter, aliases));
        }

        var totalItems = await items.CountAsync(cancellationToken);
        var totalPages = pageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling((double)totalItems / pageSize));

        if (totalItems > 0)
        {
            pageIndex = Math.Clamp(pageIndex, 0, totalPages - 1);
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                items = items.OrderBy(_config, Translate(sortBy, aliases));
            }

            if (pageSize > 0)
            {
                items = items.Skip(pageIndex * pageSize).Take(pageSize);
            }
        }
        else
        {
            pageIndex = 0;
        }

        return new()
        {
            SortBy = sortBy,
            PageSize = pageSize,
            PageIndex = pageIndex,
            TotalPages = totalPages,
            TotalItems = totalItems,
            Items = totalItems == 0 ? [] : await items.ToListAsync(cancellationToken),
        };
    }

    private static string Translate(string expression, IReadOnlyDictionary<string, string>? aliases)
    {
        if (aliases is null)
        {
            return expression;
        }

        return ExpressionTokens().Replace(expression, token =>
        {
            var member = token.Groups["member"];
            return member.Success && aliases.TryGetValue(member.Value, out var mapped) ? mapped : token.Value;
        });
    }

    [GeneratedRegex(""" "(?:\\.|[^"\\])*" | '(?:\\.|[^'\\])*' | (?<![.\w])(?<member>[\p{L}_][\p{L}\p{N}_]*) """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex ExpressionTokens();
}
