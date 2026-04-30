using System.Security.Principal;

public class Customer : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Address { get; private set; }

    public Guid AccountId { get; private set; }
    public Account Account { get; private set; } = default!;

    public bool IsActive { get; private set; }

    private Customer() { }

    public Customer(string name, Guid accountId)
    {
        Name = name;
        AccountId = accountId;
        IsActive = true;
    }
}