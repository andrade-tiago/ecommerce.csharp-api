namespace Application.DTOs;

public class Pagination<T>
{
    public int PageSize { get; set; }
    public int PageNumber { get; set; }
    public int TotalItems { get; set; }
    public IEnumerable<T> Content { get; set; } = [];

    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
}
