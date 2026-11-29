using Microsoft.Extensions.DependencyInjection;
using TireManagement.DAL.Repos.Abstraction;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.DAL.Common
{
    public static class ModularInDAL
    {
        public static IServiceCollection AddBusinessInDAL(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<IWarehouseRepo, WarehouseRepo>();
            services.AddScoped<ICategoryRepo, CategoryRepo>();
            services.AddScoped<IBrandRepo, BrandRepo>();
            services.AddScoped<IUnitRepo, UnitRepo>();
            services.AddScoped<IProductRepo, ProductRepo>();
            services.AddScoped<IWarehouseStockRepo, WarehouseStockRepo>();
            services.AddScoped<IStockTransactionRepo, StockTransactionRepo>();
            services.AddScoped<IStockTransferRepo, StockTransferRepo>();
            services.AddScoped<IStockAdjustmentRepo, StockAdjustmentRepo>();
            services.AddScoped<ICurrencyRepo, CurrencyRepo>();
            services.AddScoped<ICurrencyExchangeRateRepo, CurrencyExchangeRateRepo>();
            services.AddScoped<ICompanyRepo, CompanyRepo>();
            services.AddScoped<ISupplierRepo, SupplierRepo>();
            services.AddScoped<ISupplierTransactionRepo, SupplierTransactionRepo>();
            services.AddScoped<ISupplierPaymentRepo, SupplierPaymentRepo>();
            services.AddScoped<ICustomerRepo, CustomerRepo>();
            services.AddScoped<ICustomerTransactionRepo, CustomerTransactionRepo>();
            services.AddScoped<ICustomerPaymentRepo, CustomerPaymentRepo>();
            services.AddScoped<IPurchaseInvoiceRepo, PurchaseInvoiceRepo>();
            services.AddScoped<ISalesInvoiceRepo, SalesInvoiceRepo>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        public static IServiceCollection AddDALServices(this IServiceCollection services)
            => services.AddBusinessInDAL();
    }
}
