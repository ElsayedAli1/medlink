using MedLink.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedLink.Domain.Entities
{
    public class Hospital:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    }
}
