namespace MedLink.Application.Constants;

public static class Roles
{
    public const string Patient = "Patient";
    public const string Doctor = "Doctor";
    public const string Receptionist = "Receptionist";
    public const string Lab = "Lab";
    public const string HospitalAdmin = "HospitalAdmin";
    public const string Admin = "Admin";

    public static readonly string[] All = [Patient, Doctor, Receptionist, Lab, HospitalAdmin, Admin];
}