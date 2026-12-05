using MedLink.Domain.Common;
using MedLink.Domain.Enums;

namespace MedLink.Domain.Entities;

public class AccessLog : BaseEntity
{
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public Guid? HospitalId { get; set; }
    public Hospital? Hospital { get; set; }

    public string AccessedByUserId { get; set; } = string.Empty;

    public AccessType AccessType { get; set; } = AccessType.Normal;
    public string? Reason { get; set; }
}