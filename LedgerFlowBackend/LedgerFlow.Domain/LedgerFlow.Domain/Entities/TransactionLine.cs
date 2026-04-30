using System.Security.Principal;

public class TransactionLine : BaseEntity
{
    public Guid TransactionId { get; private set; }
    public Transaction Transaction { get; private set; } = default!;

    public Guid LedgerAccountId { get; private set; }
    public LedgerAccount LedgerAccount { get; private set; } = default!;
    public decimal DebitAmount { get; private set; }
    public decimal CreditAmount { get; private set; }

    public Guid? CustomerId { get; private set; }
    public Customer? Customer { get; private set; }

    public Guid? SupplierId { get; private set; }
    public Supplier? Supplier { get; private set; }

    private TransactionLine() { }

    public TransactionLine(Guid ledgerAccountId, decimal debit, decimal credit)
    {
        LedgerAccountId = ledgerAccountId;
        DebitAmount = debit;
        CreditAmount = credit;
    }
}