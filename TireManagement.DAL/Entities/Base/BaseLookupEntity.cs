using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireManagement.DAL.Entities.Base
{
    public abstract class BaseLookupEntity : BaseAuditableEntity
    {
        // Lookup code and names.
        public string Code { get; set; } = string.Empty;

        public string NameAr { get; set; } = string.Empty;

        public string NameEn { get; set; } = string.Empty;

        // Availability and display order.
        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; }
    }
}
