namespace Application.Models;

public class TokenPayload
{
    public Guid CustomerId { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
}
