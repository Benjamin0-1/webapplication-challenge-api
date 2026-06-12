namespace Api.Dtos;

public class PaginatedDto<T>
{
    public int CurrentPage { get; set; }
    
    public int PageSize { get; set; }
    
    public int TotalItems { get; set; }
    
    public int PageCount => (int)Math.Ceiling((double)TotalItems / PageSize);
    
    public bool HasPreviousPage => CurrentPage > 1;
    
    public bool HasNextPage => CurrentPage < PageCount;
    
    public IEnumerable<T> Data { get; set; } = [];
}
