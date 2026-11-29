using Microsoft.EntityFrameworkCore;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Entities.Customers;
using TireManagement.DAL.Entities.MasterData;
using TireManagement.DAL.Entities.Products;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Entities.Sales;
using TireManagement.DAL.Entities.Suppliers;
using TireManagement.DAL.Interfaces;
using TireManagement.DAL.Entities.Finance;

namespace TireManagement.DAL.Database
{
    public class ApplicationDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUser;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService currentUser)
        : base(options)
        {
            _currentUser = currentUser;
        }



        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<TransactionLine> TransactionLines => Set<TransactionLine>();
        public DbSet<TireManagement.DAL.Entities.Finance.CashBankAccount> CashBankAccounts => Set<TireManagement.DAL.Entities.Finance.CashBankAccount>();
        public DbSet<GoodsReceivedNote> GoodsReceivedNotes => Set<GoodsReceivedNote>();

        public DbSet<TireManagement.DAL.Entities.Shipping.Shipper> Shippers => Set<TireManagement.DAL.Entities.Shipping.Shipper>();

        public DbSet<Category> Categories => Set<Category>();

        public DbSet<Brand> Brands => Set<Brand>();

        public DbSet<Unit> Units => Set<Unit>();

        public DbSet<Product> Products => Set<Product>();

        public DbSet<WarehouseStock> WarehouseStocks
        {
            get;
            set;
        }

        public DbSet<StockTransaction> StockTransactions
        {
            get;
            set;
        }

        public DbSet<StockTransfer> StockTransfers
        {
            get;
            set;
        }

        public DbSet<StockTransferDetail> StockTransferDetails
        {
            get;
            set;
        }

        public DbSet<StockAdjustment> StockAdjustments
        {
            get;
            set;
        }

        public DbSet<StockAdjustmentDetail> StockAdjustmentDetails
        {
            get;
            set;
        }

        public DbSet<Currency> Currencies
        {
            get;
            set;
        }

        public DbSet<CurrencyExchangeRate> CurrencyExchangeRates
        {
            get;
            set;
        }

        public DbSet<Company> Companies
        {
            get;
            set;
        }

        public DbSet<Supplier> Suppliers
        {
            get;
            set;
        }

        public DbSet<SupplierTransaction> SupplierTransactions
        {
            get;
            set;
        }
        public DbSet<SupplierPayment> SupplierPayments
        {
            get;
            set;
        }

        public DbSet<Customer> Customers
        {
            get;
            set;
        }

        public DbSet<CustomerTransaction> CustomerTransactions
        {
            get;
            set;
        }

        public DbSet<CustomerPayment> CustomerPayments
        {
            get;
            set;
        }

        public DbSet<PurchaseInvoice> PurchaseInvoices
        { get; set; }

        public DbSet<PurchaseInvoiceDetail> PurchaseInvoiceDetails
        { get; set; }

        public DbSet<SalesInvoice> SalesInvoices
        { get; set; }

        public DbSet<SalesInvoiceDetail> SalesInvoiceDetails
        { get; set; }

        public override int SaveChanges()
        {
            ApplyAuditAndSoftDelete();
            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditAndSoftDelete();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            ApplyAuditAndSoftDelete();
            return await base.SaveChangesAsync(cancellationToken);
        }

        public override async Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            ApplyAuditAndSoftDelete();
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void ApplyAuditAndSoftDelete()
        {
            var entries = ChangeTracker.Entries<BaseAuditableEntity>();
            var userId = _currentUser?.UserId;

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                    entry.Entity.CreatedBy = userId;
                    entry.Entity.IsDeleted = false;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModifiedDate = DateTime.UtcNow;
                    entry.Entity.ModifiedBy = userId;
                }

                if (entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedDate = DateTime.UtcNow;
                    entry.Entity.DeletedBy = userId;
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);


            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly);

            foreach (var entityType in modelBuilder.Model
    .GetEntityTypes())
            {

                if (typeof(BaseAuditableEntity)
                    .IsAssignableFrom(entityType.ClrType))
                {

                    var method = typeof(ApplicationDbContext)
                        .GetMethod(
                        nameof(ApplySoftDeleteFilter),
                        System.Reflection.BindingFlags.Static |
                        System.Reflection.BindingFlags.NonPublic)
                        ?.MakeGenericMethod(entityType.ClrType);



                    method?.Invoke(null,
                        new object[] { modelBuilder });

                }

            }

        }

        private static void ApplySoftDeleteFilter<T>(
    ModelBuilder builder)
    where T : BaseAuditableEntity
        {

            builder.Entity<T>()
                .HasQueryFilter(
                    x => !x.IsDeleted);

        }
    }
}
