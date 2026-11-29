using TireManagement.DAL.Entities.Shipping;
namespace TireManagement.DAL.Repos.Abstraction;
public interface IShipperRepo : IGenericRepository<Shipper>
{
    Shipper CreateShipper(ShipperDetails details);
    void UpdateShipper(Shipper shipper, ShipperDetails details);
    void DeleteShipper(Shipper shipper);
}
