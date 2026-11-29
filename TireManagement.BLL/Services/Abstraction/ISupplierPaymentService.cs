using TireManagement.BLL.VModels.Suppliers;
using TireManagement.DAL.Entities.Suppliers;

namespace TireManagement.BLL.Services.Abstraction;

public interface ISupplierPaymentService
{
    Task<Guid> CreateAsync(
        SupplierPaymentCreateDto dto);

    Task PostAsync(Guid id);

    Task CancelAsync(Guid id);

    Task<SupplierPayment?> GetByIdAsync(
        Guid id);

    Task<IEnumerable<SupplierPayment>>
        GetAllAsync();
}