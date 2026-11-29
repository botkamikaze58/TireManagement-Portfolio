using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Shipping;
using TireManagement.DAL.Repos.Abstraction;
namespace TireManagement.DAL.Repos.Implementation;
public class ShipperRepo : GenericRepository<Shipper>, IShipperRepo
{
    public ShipperRepo(ApplicationDbContext context) : base(context)
    {
    }

    public Shipper CreateShipper(ShipperDetails details)
    {
        var shipper = new Shipper();
        shipper.Create(details);
        return shipper;
    }
    public void UpdateShipper(Shipper shipper, ShipperDetails details) => shipper.Update(details);
    public void DeleteShipper(Shipper shipper) => shipper.Delete();
}
