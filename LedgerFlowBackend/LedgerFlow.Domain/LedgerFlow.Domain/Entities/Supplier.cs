public class Supplier : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string? Phone { get; private set; }
    public string? Address { get; private set; }

    public Guid LedgerAccountId { get; private set; }
    public LedgerAccount LedgerAccount { get; private set; } = default!;

    public bool IsActive { get; private set; }

    private Supplier() { }

    public Supplier(string name, Guid ledgerAccountId)
    {
        Name = name;
        LedgerAccountId = ledgerAccountId;
        IsActive = true;
    }
}