using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireManagement.BLL.VModels.Warehouses
{
    public class WarehouseDto
    {
        public Guid Id { get; set; }

        public Guid? ParentWarehouseId { get; set; }

        public string? ParentWarehouseName { get; set; }

        public bool IsMainWarehouse => ParentWarehouseId == null;

        public string Code { get; set; } = string.Empty;

        public string NameAr { get; set; } = string.Empty;

        public string NameEn { get; set; } = string.Empty;

        public string? Location { get; set; }

        public string? Phone { get; set; }

        public bool IsActive { get; set; }
    }
}
