using System.Security.Principal;

public class Supplier : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string? Phone { get; private set; }
    public string? Address { get; private set; }

    public Guid AccountId { get; private set; }
    public Account Account { get; private set; } = default!;

    public bool IsActive { get; private set; }

    private Supplier() { }

    public Supplier(string name, Guid accountId)
    {
        Name = name;
        AccountId = accountId;
        IsActive = true;
    }
}