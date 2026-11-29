using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Mapper;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.Services.Implementation;

namespace TireManagement.BLL.Common
{
    public static class ModularBLL
    {
        public static IServiceCollection AddBusinessInBll(this IServiceCollection services)
            => AddBLLServices(services);

        public static IServiceCollection AddBLLServices(this IServiceCollection services)
        {
            services.AddScoped<IWarehouseService, WarehouseService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<IUnitService, UnitService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IStockTransferService, StockTransferService>();
            services.AddScoped<IStockAdjustmentService, StockAdjustmentService>();
            services.AddScoped<ICurrencyService, CurrencyService>();
            services.AddScoped<ICurrencyExchangeRateService, CurrencyExchangeRateService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<ICashBankAccountService, CashBankAccountService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IMoneyTransferService, MoneyTransferService>();
            services.AddScoped<IMoneyService, MoneyService>();
            services.AddScoped<IMoneyPaymentService, MoneyPaymentService>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<IShipperService, ShipperService>();
            services.AddScoped<IPurchaseInvoiceService, PurchaseInvoiceService>();
            services.AddScoped<IGoodsReceivedNoteService, GoodsReceivedNoteService>();
            services.AddScoped<ISupplierAccountService, SupplierAccountService>();
            services.AddScoped<ISupplierPaymentService, SupplierPaymentService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ICustomerAccountService, CustomerAccountService>();
            services.AddScoped<ICustomerPaymentService, CustomerPaymentService>();
            services.AddScoped<ISalesInvoiceService, SalesInvoiceService>();

            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<CategoryProfile>();
                cfg.AddProfile<BrandProfile>();
                cfg.AddProfile<ProductProfile>();
                cfg.AddProfile<CustomerProfile>();
                cfg.AddProfile<CompanyProfile>();
                cfg.AddProfile<CashBankAccountProfile>();
                cfg.AddProfile<AccountProfile>();
                cfg.AddProfile<TransactionProfile>();
                cfg.AddProfile<MoneyTransferProfile>();
                cfg.AddProfile<MoneyProfile>();
                cfg.AddProfile<CurrencyProfile>();
                cfg.AddProfile<SupplierProfile>();
                cfg.AddProfile<ShipperProfile>();
                cfg.AddProfile<WarehouseProfile>();
                cfg.AddProfile<UnitProfile>();
                cfg.AddProfile<CurrencyExchangeRateProfile>();
                cfg.AddProfile<PurchaseInvoiceProfile>();
                cfg.AddProfile<GoodsReceivedNoteProfile>();
                cfg.AddProfile<SalesInvoiceProfile>();
                cfg.AddProfile<StockTransferProfile>();
            });

            return services;
        }
    }
}
