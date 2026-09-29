namespace Tomouh.Auth.Contracts.Requests;

public class GetUsersFiltrationRequest
{
    public string? SearchTerm { get; set; } = null;
    public string? Email { get; set; } = null;
    public List<Guid>? Ids { get; set; } = null;
    public Dictionary<string, string>? Metadata { get; set; } = null;
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 12;
}
