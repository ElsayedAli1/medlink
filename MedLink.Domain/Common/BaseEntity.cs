using System;
using System.Collections.Generic;
using System.Text;

namespace MedLink.Domain.Common
{
   public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;// Set the default value to the current UTC time توقيت عالمى 2
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } 
    }
}
