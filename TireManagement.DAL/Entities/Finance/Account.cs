using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Finance;

public class Account : BaseAuditableEntity
{
    public Account()
    {
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public AccountType AccountType { get; private set; }
    public bool IsActive { get; private set; }

    // Assigned automatically from company settings by the future service.
    public Guid CompanyId { get; private set; }
    public Company Company { get; private set; } = null!;

    // Only cash/bank asset accounts link to an existing treasury or bank account.
    public Guid? CashBankAccountId { get; private set; }
    public CashBankAccount? CashBankAccount { get; private set; }

    public void Create(AccountDetails details, Guid companyId)
    {
        if (CompanyId != Guid.Empty)
            throw new InvalidOperationException("This account has already been created.");
        if (companyId == Guid.Empty)
            throw new InvalidOperationException("Company setup is required.");
        Validate(details);
        CompanyId = companyId;
        AccountType = details.AccountType;
        CashBankAccountId = details.CashBankAccountId;
        ApplyDetails(details);
    }

    public void Update(AccountDetails details)
    {
        if (CompanyId == Guid.Empty || IsDeleted)
            throw new InvalidOperationException("Account is not available for editing.");
        Validate(details);
        if (details.AccountType != AccountType || details.CashBankAccountId != CashBankAccountId)
            throw new InvalidOperationException("Account type and treasury/bank link cannot be changed. Create another account instead.");
        ApplyDetails(details);
    }

    private static void Validate(AccountDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        if (string.IsNullOrWhiteSpace(details.Code) || details.Code.Trim().Length > 30)
            throw new InvalidOperationException("Enter a account code of up to 30 characters.");
        if (string.IsNullOrWhiteSpace(details.Name) || details.Name.Trim().Length > 200)
            throw new InvalidOperationException("Enter a account name of up to 200 characters.");
        if (!Enum.IsDefined(details.AccountType))
            throw new InvalidOperationException("Select a valid account type.");
        if (details.CashBankAccountId == Guid.Empty)
            throw new InvalidOperationException("Select a valid cash or bank account or leave it empty.");
        if (details.CashBankAccountId.HasValue && details.AccountType != AccountType.Asset)
            throw new InvalidOperationException("A treasury or bank account must be an asset account.");
    }

    private void ApplyDetails(AccountDetails details)
    {
        Code = details.Code.Trim();
        Name = details.Name.Trim();
        IsActive = details.IsActive;
    }
}
