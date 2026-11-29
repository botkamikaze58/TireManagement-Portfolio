using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Entities.Inventory
{
    public class Warehouse : BaseLookupEntity
    {
        internal Warehouse()
        {
        }

        public void Create(WarehouseDetails details)
        {
            ParentWarehouseId = details.ParentWarehouseId;
            Code = details.Code.Trim();
            NameAr = details.NameAr.Trim();
            NameEn = details.NameEn.Trim();
            Location = details.Location?.Trim();
            Phone = details.Phone?.Trim();
            IsActive = details.IsActive;
        }

        public void Update(WarehouseDetails details)
        {
            ParentWarehouseId = details.ParentWarehouseId;
            Code = details.Code.Trim();
            NameAr = details.NameAr.Trim();
            NameEn = details.NameEn.Trim();
            Location = details.Location?.Trim();
            Phone = details.Phone?.Trim();
            IsActive = details.IsActive;
        }

        // A warehouse without a parent is the main warehouse; child warehouses are subwarehouses.
        public Guid? ParentWarehouseId { get; set; }

        public string? Location { get; set; }

        public string? Phone { get; set; }

        public virtual Warehouse? ParentWarehouse { get; set; }

        public virtual ICollection<Warehouse> SubWarehouses { get; set; } = new List<Warehouse>();

        public virtual ICollection<WarehouseStock> Stocks
        {
            get;
            set;
        } = new List<WarehouseStock>();
    }
}
