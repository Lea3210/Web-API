namespace DTOs
{
    public record PagedResultDTO<T>(IEnumerable<T> Items, int TotalCount);
}
