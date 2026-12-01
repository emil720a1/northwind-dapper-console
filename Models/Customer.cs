namespace DatabaseLab31.Models;

public sealed class Customer
{
    public string CustomerId { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;

    public string? Country { get; set; }
}