using Microsoft.EntityFrameworkCore;

namespace exam_system.Features.Shared
{
    public static class PaginationExtensions
    {
        public static async Task<PaginatedResult<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query,
            PaginationRequest request,
            CancellationToken cancellationToken = default)
        {
            var totalCount = await query.CountAsync(cancellationToken);

            if (!TryCalculate(request.PageNumber, request.PageSize, out var offset))
                throw new ArgumentOutOfRangeException(nameof(request), "Invalid pagination range");

            var items = await query
                .Skip(offset)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            return new PaginatedResult<T>
            {
                Items = items,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }

        private static bool TryCalculate(int pageNumber, int pageSize, out int offset)
        {
            offset = 0;

            if (pageNumber < 1 || pageSize < 1)
                return false;

            var value = ((long)pageNumber - 1) * pageSize;
            if (value > int.MaxValue)
                return false;

            offset = (int)value;
            return true;
        }
    }

}
