public class Transaction : BaseEntity
{
    public string VoucherNumber { get; private set; } = default!;
    public DateTime Date { get; private set; }

    public Guid FiscalYearId { get; private set; }
    public FiscalYear FiscalYear { get; private set; } = default!;

    public VoucherType VoucherType { get; private set; }

    public string? Reference { get; private set; }
    public string? Description { get; private set; }

    public bool IsPosted { get; private set; }

    public bool IsReversed { get; private set; }
    public Guid? ReversalTransactionId { get; private set; }

    public ICollection<TransactionLine> Lines { get; private set; } = new List<TransactionLine>();

    private Transaction() { }

    public Transaction(string voucherNumber, DateTime date, Guid fiscalYearId, VoucherType type)
    {
        VoucherNumber = voucherNumber;
        Date = date;
        FiscalYearId = fiscalYearId;
        VoucherType = type;
    }

    public void AddLine(TransactionLine line)
    {
        Lines.Add(line);
    }

    public void MarkPosted()
    {
        IsPosted = true;
    }
}