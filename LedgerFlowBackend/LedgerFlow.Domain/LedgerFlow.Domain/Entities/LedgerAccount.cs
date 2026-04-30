using LedgerFlow.Domain.Entities;

public class LedgerAccount : AccountBase
{
    public Guid ParentAccountId { get; private set; }
    public ParentAccount ParentAccount { get; private set; }

    public bool AllowManualEntry { get; private set; }

    public ICollection<TransactionLine> TransactionLines { get; private set; } = new List<TransactionLine>();

    private LedgerAccount() { }

    public LedgerAccount(string code, string name, AccountType type, Guid parentAccountId)
        : base(code, name, type)
    {
        ParentAccountId = parentAccountId;
        AllowManualEntry = true;
    }

    public void DisableManualEntry()
    {
        AllowManualEntry = false;
        MarkAsModified();
    }
}