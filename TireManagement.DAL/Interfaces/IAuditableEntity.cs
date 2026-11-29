using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TireManagement.DAL.Interfaces
{
    public interface IAuditableEntity
    {
        DateTime CreatedDate { get; set; }

        string? CreatedBy { get; set; }

        DateTime? ModifiedDate { get; set; }

        string? ModifiedBy { get; set; }

        bool IsDeleted { get; set; }

        DateTime? DeletedDate { get; set; }

        string? DeletedBy { get; set; }
    }
}
