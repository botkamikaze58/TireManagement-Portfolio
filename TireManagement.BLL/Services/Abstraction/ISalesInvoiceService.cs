using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.BLL.VModels.Sales;

namespace TireManagement.BLL.Services.Abstraction;

public interface ISalesInvoiceService
{
    Task<IEnumerable<SalesInvoiceDto>> GetAllAsync();

    Task<SalesInvoiceDto?> GetByIdAsync(Guid id);

    Task<Guid> CreateAsync(SalesInvoiceCreateDto model);

    Task UpdateAsync(SalesInvoiceUpdateDto model);

    Task DeleteAsync(Guid id);

    Task PostAsync(Guid id);

    Task CancelAsync(Guid id);
}
