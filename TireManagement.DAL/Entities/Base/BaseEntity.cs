using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.DAL.Interfaces;

namespace TireManagement.DAL.Entities.Base
{
    public abstract class BaseEntity : IEntity
    {
        // Unique identifier shared by entities.
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
