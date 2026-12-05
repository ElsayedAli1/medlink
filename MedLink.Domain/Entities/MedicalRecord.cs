using MedLink.Domain.Common;
using MedLink.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedLink.Domain.Entities
{
    public class MedicalRecord:BaseEntity
    {
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public Guid HospitalId { get; set; }
        public Hospital Hospital { get; set; } = null!;

        public string AddedByUserId { get; set; } = string.Empty;

        public RecordType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public string? FilePath { get; set; }

    }
}
