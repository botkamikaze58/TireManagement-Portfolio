using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.BLL.VModels.Warehouses;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class WarehouseService : IWarehouseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public WarehouseService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<WarehouseDto>> GetWarehousesAsync()
    {
        var orderedWarehouseQuery = _unitOfWork.Warehouses
            .GetQueryable()
            .OrderBy(warehouse => warehouse.ParentWarehouseId)
            .ThenBy(warehouse => warehouse.Code);

        var warehouseDtos = await orderedWarehouseQuery
            .ProjectTo<WarehouseDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return warehouseDtos;
    }

    public async Task<WarehouseDto?> GetWarehouseByIdAsync(Guid warehouseId)
    {
        var matchingWarehouseQuery = _unitOfWork.Warehouses
            .GetQueryable()
            .Where(warehouse => warehouse.Id == warehouseId);

        var warehouseDto = await matchingWarehouseQuery
            .ProjectTo<WarehouseDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        return warehouseDto;
    }

    public async Task<Guid> CreateWarehouseAsync(CreateWarehouseDto createDto)
    {
        await EnsureParentWarehouseIsValidAsync(createDto.ParentWarehouseId);
        await EnsureWarehouseCodeIsUniqueAsync(createDto.Code, createDto.ParentWarehouseId);

        var warehouseDetails = _mapper.Map<WarehouseDetails>(createDto);
        var warehouse = _unitOfWork.Warehouses.CreateWarehouse(warehouseDetails);
        await _unitOfWork.Warehouses.AddAsync(warehouse);

        await _unitOfWork.SaveAsync();
        return warehouse.Id;
    }

    public async Task UpdateWarehouseAsync(UpdateWarehouseDto updateDto)
    {
        var warehouseToUpdate = await _unitOfWork.Warehouses.GetByIdAsync(updateDto.Id);
        if (warehouseToUpdate == null)
            throw new InvalidOperationException("Warehouse not found.");

        EnsureWarehouseIsNotItsOwnParent(updateDto);
        await EnsureWarehouseCanBecomeSubwarehouseAsync(warehouseToUpdate, updateDto.ParentWarehouseId);
        await EnsureMainWarehouseCanBeDeactivatedAsync(warehouseToUpdate, updateDto.IsActive);

        await EnsureParentWarehouseIsValidAsync(updateDto.ParentWarehouseId, updateDto.Id);
        await EnsureWarehouseCodeIsUniqueAsync(updateDto.Code, updateDto.ParentWarehouseId, updateDto.Id);

        var warehouseDetails = _mapper.Map<WarehouseDetails>(updateDto);
        _unitOfWork.Warehouses.UpdateWarehouse(warehouseToUpdate, warehouseDetails);
        _unitOfWork.Warehouses.Update(warehouseToUpdate);

        await _unitOfWork.SaveAsync();
    }

    private static void EnsureWarehouseIsNotItsOwnParent(UpdateWarehouseDto updateDto)
    {
        if (updateDto.ParentWarehouseId == updateDto.Id)
            throw new InvalidOperationException("A warehouse cannot be its own parent.");
    }

    private async Task EnsureWarehouseCanBecomeSubwarehouseAsync(Warehouse warehouse, Guid? newParentWarehouseId)
    {
        if (!newParentWarehouseId.HasValue)
            return;

        var warehouseHasSubwarehouses = await _unitOfWork.Warehouses.ExistsAsync(subwarehouse =>
            subwarehouse.ParentWarehouseId == warehouse.Id && !subwarehouse.IsDeleted);

        if (warehouseHasSubwarehouses)
            throw new InvalidOperationException("The main warehouse cannot become a subwarehouse while it has subwarehouses.");
    }

    private async Task EnsureMainWarehouseCanBeDeactivatedAsync(Warehouse warehouse, bool shouldBeActive)
    {
        if (shouldBeActive || warehouse.ParentWarehouseId != null)
            return;

        var hasActiveSubwarehouses = await _unitOfWork.Warehouses.ExistsAsync(subwarehouse =>
            subwarehouse.ParentWarehouseId == warehouse.Id && subwarehouse.IsActive && !subwarehouse.IsDeleted);

        if (hasActiveSubwarehouses)
            throw new InvalidOperationException("Deactivate or move this warehouse's subwarehouses first.");
    }

    public async Task DeleteWarehouseAsync(Guid warehouseId)
    {
        var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(warehouseId);
        if (warehouse == null)
            return;

        var hasSubWarehouses = await _unitOfWork.Warehouses.ExistsAsync(subwarehouse =>
            subwarehouse.ParentWarehouseId == warehouseId && !subwarehouse.IsDeleted);
        if (hasSubWarehouses)
            throw new InvalidOperationException("Move or delete this warehouse's subwarehouses first.");

        var hasWarehouseStock = await _unitOfWork.WarehouseStocks.ExistsAsync(
            stock => stock.WarehouseId == warehouseId && !stock.IsDeleted);

        var hasStockTransactions = await _unitOfWork.StockTransactions.ExistsAsync(
            transaction => transaction.WarehouseId == warehouseId && !transaction.IsDeleted);

        var hasPurchaseInvoices = await _unitOfWork.PurchaseInvoices.ExistsAsync(
            invoice => invoice.WarehouseId == warehouseId && !invoice.IsDeleted);

        var hasSalesInvoices = await _unitOfWork.SalesInvoices.ExistsAsync(
            invoice => !invoice.IsDeleted &&
                (invoice.WarehouseId == warehouseId || invoice.Details.Any(line => line.WarehouseId == warehouseId)));

        var hasStockTransfers = await _unitOfWork.StockTransfers.ExistsAsync(transfer =>
            (transfer.FromWarehouseId == warehouseId || transfer.ToWarehouseId == warehouseId) &&
            !transfer.IsDeleted);

        var hasStockAdjustments = await _unitOfWork.StockAdjustments.ExistsAsync(
            adjustment => adjustment.WarehouseId == warehouseId && !adjustment.IsDeleted);

        var hasGoodsReceivedNotes = await _unitOfWork.GoodsReceivedNotes.ExistsAsync(
            note => note.WarehouseId == warehouseId && !note.IsDeleted);

        if (hasWarehouseStock || hasStockTransactions || hasPurchaseInvoices || hasSalesInvoices || hasStockTransfers || hasStockAdjustments || hasGoodsReceivedNotes)
            throw new InvalidOperationException("This warehouse has stock or transaction history. Deactivate it instead.");

        _unitOfWork.Warehouses.Delete(warehouse);
        await _unitOfWork.SaveAsync();
    }

    private async Task EnsureParentWarehouseIsValidAsync(Guid? parentWarehouseId, Guid? currentWarehouseId = null)
    {
        if (!parentWarehouseId.HasValue)
        {
            bool anotherMainWarehouseExists;

            if (currentWarehouseId.HasValue)
            {
                var warehouseBeingEditedId = currentWarehouseId.Value;

                anotherMainWarehouseExists = await _unitOfWork.Warehouses.ExistsAsync(warehouse =>
                    warehouse.ParentWarehouseId == null &&
                    warehouse.Id != warehouseBeingEditedId &&
                    !warehouse.IsDeleted);
            }
            else
            {
                anotherMainWarehouseExists = await _unitOfWork.Warehouses.ExistsAsync(warehouse =>
                    warehouse.ParentWarehouseId == null &&
                    !warehouse.IsDeleted);
            }

            if (anotherMainWarehouseExists)
                throw new InvalidOperationException(
                    "Another main warehouse already exists. Select it as the parent to create a subwarehouse.");

            return;
        }

        var parentWarehouse = await _unitOfWork.Warehouses.GetByIdAsync(parentWarehouseId.Value);
        if (parentWarehouse == null || !parentWarehouse.IsActive || parentWarehouse.ParentWarehouseId != null)
            throw new InvalidOperationException(
                "The selected parent warehouse was not found, is inactive, or is not a main warehouse. Select an active main warehouse.");
    }

    private async Task EnsureWarehouseCodeIsUniqueAsync(string code, Guid? parentWarehouseId, 
        Guid? warehouseIdBeingUpdated = null)
    {
        var cleanedCode = code.Trim();
        bool warehouseCodeAlreadyExists;

        if (warehouseIdBeingUpdated.HasValue)
        {
            var warehouseToIgnoreId = warehouseIdBeingUpdated.Value;

            warehouseCodeAlreadyExists = await _unitOfWork.Warehouses.ExistsAsync(warehouse =>
                warehouse.Id != warehouseToIgnoreId &&
                warehouse.ParentWarehouseId == parentWarehouseId &&
                warehouse.Code == cleanedCode &&
                !warehouse.IsDeleted);
        }
        else
        {
            warehouseCodeAlreadyExists = await _unitOfWork.Warehouses.ExistsAsync(warehouse =>
                warehouse.ParentWarehouseId == parentWarehouseId &&
                warehouse.Code == cleanedCode &&
                !warehouse.IsDeleted);
        }

        if (warehouseCodeAlreadyExists)
            throw new InvalidOperationException("Warehouse code already exists under this parent.");
    }
}
