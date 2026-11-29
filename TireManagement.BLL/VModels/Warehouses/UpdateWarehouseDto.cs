using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireManagement.BLL.VModels.Warehouses
{
    public class UpdateWarehouseDto
    {
        [Required]
        public Guid Id { get; set; }

        public Guid? ParentWarehouseId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string NameAr { get; set; } = string.Empty;

        [MaxLength(200)]
        public string NameEn { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Location { get; set; }

        [MaxLength(30)]
        public string? Phone { get; set; }

        public bool IsActive { get; set; }
    }
}
