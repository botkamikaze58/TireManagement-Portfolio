using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Entities.Finance;

public class CashBankAccount : BaseAuditableEntity
{
    public CashBankAccount()
    {
    }

    // Account identification.
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public CashBankAccountType AccountType { get; set; }

    // Assigned from the single configured company, not from account form inputs.
    public Guid CompanyId { get; private set; }
    public virtual Company Company { get; set; } = null!;

    // Each account holds one currency.
    public Guid CurrencyId { get; set; }
    public virtual Currency Currency { get; set; } = null!;

    // Required for a treasury; empty for a shared company bank account.
    public Guid? WarehouseId { get; set; }
    public virtual Warehouse? Warehouse { get; set; }

    // Bank details apply only to bank accounts.
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public bool IsActive { get; set; } = true;

    // Balances will come from confirmed account entries, not editable account fields.
    public void Create(CashBankAccountDetails details, Guid companyId)
    {
        if (companyId == Guid.Empty)
            throw new InvalidOperationException("Set up company details before creating cash and bank accounts.");

        ApplyDetails(details);
        CompanyId = companyId;
        IsDeleted = false;
    }

    public void Update(CashBankAccountDetails details)
    {
        if (IsDeleted)
            throw new InvalidOperationException("A deleted cash or bank account cannot be updated.");

        ApplyDetails(details);
    }

    public void Delete()
    {
        // The service must reject deletion of an account with transaction history.
        IsDeleted = true;
        IsActive = false;
    }

    private void ApplyDetails(CashBankAccountDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);

        if (string.IsNullOrWhiteSpace(details.Code))
            throw new InvalidOperationException("Cash or bank account code is required.");
        if (string.IsNullOrWhiteSpace(details.Name))
            throw new InvalidOperationException("Cash or bank account name is required.");
        if (details.CurrencyId == Guid.Empty)
            throw new InvalidOperationException("Select the account currency.");

        if (details.AccountType == CashBankAccountType.WarehouseTreasury)
        {
            if (!details.WarehouseId.HasValue || details.WarehouseId == Guid.Empty)
                throw new InvalidOperationException("Select a warehouse for this treasury.");
            if (!string.IsNullOrWhiteSpace(details.BankName) || !string.IsNullOrWhiteSpace(details.BankAccountNumber))
                throw new InvalidOperationException("A warehouse treasury cannot have bank details.");
        }
        else if (details.AccountType == CashBankAccountType.BankAccount)
        {
            if (details.WarehouseId.HasValue)
                throw new InvalidOperationException("A shared company bank account cannot belong to a warehouse.");
            if (string.IsNullOrWhiteSpace(details.BankName))
                throw new InvalidOperationException("Bank name is required for a bank account.");
        }
        else
        {
            throw new InvalidOperationException("Select warehouse treasury or bank account.");
        }

        Code = details.Code.Trim();
        Name = details.Name.Trim();
        AccountType = details.AccountType;
        CurrencyId = details.CurrencyId;
        WarehouseId = details.WarehouseId;
        BankName = string.IsNullOrWhiteSpace(details.BankName) ? null : details.BankName.Trim();
        BankAccountNumber = string.IsNullOrWhiteSpace(details.BankAccountNumber) ? null : details.BankAccountNumber.Trim();
        IsActive = details.IsActive;
    }
}
