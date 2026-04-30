public abstract class AccountBase : BaseEntity
{
    public string Code { get; protected set; } = default!;
    public string Name { get; protected set; } = default!;
    public AccountType AccountType { get; protected set; }

    public bool IsActive { get; protected set; }

    protected AccountBase() { }

    protected AccountBase(string code, string name, AccountType type)
    {
        Code = code;
        Name = name;
        AccountType = type;
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsModified();
    }
}