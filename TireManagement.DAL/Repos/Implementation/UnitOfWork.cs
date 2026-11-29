using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Entities.Sales;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        public IWarehouseRepo Warehouses { get; }
        public ICashBankAccountRepo CashBankAccounts { get; }
        public IAccountRepo Accounts { get; }
        public ITransactionRepo Transactions { get; }
        public ICategoryRepo Categories { get; }
        public IBrandRepo Brands { get; }
        public IUnitRepo Units { get; }
        public IProductRepo Products { get; }
        public IWarehouseStockRepo WarehouseStocks { get; }
        public IStockTransactionRepo StockTransactions { get; }
        public IStockTransferRepo StockTransfers { get; }
        public IGenericRepository<StockTransferDetail> StockTransferDetails { get; }
        public IStockAdjustmentRepo StockAdjustments { get; }
        public IGenericRepository<StockAdjustmentDetail> StockAdjustmentDetails { get; }
        public ICurrencyRepo Currencies { get; }
        public ICurrencyExchangeRateRepo CurrencyExchangeRates { get; }
        public ICompanyRepo Companies { get; }
        public ISupplierRepo Suppliers { get; }
        public IShipperRepo Shippers { get; }
        public IPurchaseInvoiceRepo PurchaseInvoices { get; }
        public IGoodsReceivedNoteRepo GoodsReceivedNotes { get; }
        public IGenericRepository<PurchaseInvoiceDetail> PurchaseInvoiceDetails { get; }
        public ISupplierTransactionRepo SupplierTransactions { get; }
        public ISupplierPaymentRepo SupplierPayments { get; }
        public ICustomerRepo Customers { get; }
        public ISalesInvoiceRepo SalesInvoices { get; }
        public IGenericRepository<SalesInvoiceDetail> SalesInvoiceDetails { get; }
        public ICustomerTransactionRepo CustomerTransactions { get; }
        public ICustomerPaymentRepo CustomerPayments { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

            Warehouses = new WarehouseRepo(_context);
            CashBankAccounts = new CashBankAccountRepo(_context);
            Accounts = new AccountRepo(_context);
            Transactions = new TransactionRepo(_context);
            Categories = new CategoryRepo(_context);
            Brands = new BrandRepo(_context);
            Units = new UnitRepo(_context);
            Products = new ProductRepo(_context);
            WarehouseStocks = new WarehouseStockRepo(_context);
            StockTransactions = new StockTransactionRepo(_context);
            StockTransfers = new StockTransferRepo(_context);
            StockTransferDetails = new GenericRepository<StockTransferDetail>(_context);
            StockAdjustments = new StockAdjustmentRepo(_context);
            StockAdjustmentDetails = new GenericRepository<StockAdjustmentDetail>(_context);
            Currencies = new CurrencyRepo(_context);
            CurrencyExchangeRates = new CurrencyExchangeRateRepo(_context);
            Companies = new CompanyRepo(_context);
            Suppliers = new SupplierRepo(_context);
            Shippers = new ShipperRepo(_context);
            PurchaseInvoices = new PurchaseInvoiceRepo(_context);
            GoodsReceivedNotes = new GoodsReceivedNoteRepo(_context);
            PurchaseInvoiceDetails = new GenericRepository<PurchaseInvoiceDetail>(_context);
            SupplierTransactions = new SupplierTransactionRepo(_context);
            SupplierPayments = new SupplierPaymentRepo(_context);
            Customers = new CustomerRepo(_context);
            SalesInvoices = new SalesInvoiceRepo(_context);
            SalesInvoiceDetails = new GenericRepository<SalesInvoiceDetail>(_context);
            CustomerTransactions = new CustomerTransactionRepo(_context);
            CustomerPayments = new CustomerPaymentRepo(_context);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var x = _context.SaveChangesAsync(cancellationToken);

            return await x;
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            await _context.SaveChangesAsync();

            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task BeginSerializableTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
