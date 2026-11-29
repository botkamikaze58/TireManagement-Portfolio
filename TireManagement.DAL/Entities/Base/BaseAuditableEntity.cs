using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.DAL.Interfaces;

namespace TireManagement.DAL.Entities.Base
{
    public abstract class BaseAuditableEntity : BaseEntity, IAuditableEntity
    {
        // Creation audit.
        public DateTime CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        // Last modification audit.
        public DateTime? ModifiedDate { get; set; }

        public string? ModifiedBy { get; set; }

        // Soft-delete state and audit.
        public bool IsDeleted { get; set; }

        public DateTime? DeletedDate { get; set; }

        public string? DeletedBy { get; set; }

        // Used for optimistic concurrency checks.
        public byte[]? RowVersion { get; set; }
    }
}
