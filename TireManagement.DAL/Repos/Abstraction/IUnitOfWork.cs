using TireManagement.DAL.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Entities.Sales;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IUnitOfWork : IDisposable
    {
        IWarehouseRepo Warehouses { get; }
        ICashBankAccountRepo CashBankAccounts { get; }
        IAccountRepo Accounts { get; }
        ITransactionRepo Transactions { get; }
        ICategoryRepo Categories { get; }
        IBrandRepo Brands { get; }
        IUnitRepo Units { get; }
        IProductRepo Products { get; }
        IWarehouseStockRepo WarehouseStocks { get; }
        IStockTransactionRepo StockTransactions { get; }
        IStockTransferRepo StockTransfers { get; }
        IGenericRepository<StockTransferDetail> StockTransferDetails { get; }
        IStockAdjustmentRepo StockAdjustments { get; }
        IGenericRepository<StockAdjustmentDetail> StockAdjustmentDetails { get; }
        ICurrencyRepo Currencies { get; }
        ICurrencyExchangeRateRepo CurrencyExchangeRates { get; }
        ICompanyRepo Companies { get; }
        ISupplierRepo Suppliers { get; }
        IShipperRepo Shippers { get; }
        IPurchaseInvoiceRepo PurchaseInvoices { get; }
        IGoodsReceivedNoteRepo GoodsReceivedNotes { get; }
        IGenericRepository<PurchaseInvoiceDetail> PurchaseInvoiceDetails { get; }
        ISupplierTransactionRepo SupplierTransactions { get; }
        ISupplierPaymentRepo SupplierPayments { get; }
        ICustomerRepo Customers { get; }
        ISalesInvoiceRepo SalesInvoices { get; }
        IGenericRepository<SalesInvoiceDetail> SalesInvoiceDetails { get; }
        ICustomerTransactionRepo CustomerTransactions { get; }
        ICustomerPaymentRepo CustomerPayments { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<int> SaveAsync();

        Task BeginTransactionAsync();
        Task BeginSerializableTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
