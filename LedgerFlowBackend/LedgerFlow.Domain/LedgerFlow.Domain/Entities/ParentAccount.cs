namespace LedgerFlow.Domain.Entities;
public class ParentAccount : AccountBase
{
    public Guid? ParentAccountId { get; private set; }
    public ParentAccount? Parent { get; private set; }

    public ICollection<ParentAccount> Children { get; private set; } = new List<ParentAccount>();
    public ICollection<LedgerAccount> LedgerAccounts { get; private set; } = new List<LedgerAccount>();

    private ParentAccount() { }

    public ParentAccount(string code, string name, AccountType type, Guid? parentId = null)
        : base(code, name, type)
    {
        ParentAccountId = parentId;
    }
}