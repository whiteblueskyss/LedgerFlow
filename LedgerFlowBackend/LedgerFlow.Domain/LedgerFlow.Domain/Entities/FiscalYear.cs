public class FiscalYear : BaseEntity
{
    public string Name { get; private set; } = default!;
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }

    public bool IsActive { get; private set; }
    public bool IsClosed { get; private set; }

    public DateTime? ClosedAt { get; private set; }

    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

    private FiscalYear() { }

    public FiscalYear(string name, DateTime start, DateTime end)
    {
        Name = name;
        StartDate = start;
        EndDate = end;
        IsActive = false;
        IsClosed = false;
    }

    public void Activate() => IsActive = true;

    public void Close()
    {
        IsClosed = true;
        ClosedAt = DateTime.UtcNow;
    }
}