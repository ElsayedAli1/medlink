using AutoMapper;
using MedLink.Application.Common;
using MedLink.Application.Constants;
using MedLink.Application.DTOs.Patients;
using MedLink.Application.DTOs.Users;
using MedLink.Application.Interfaces.Repositories;
using MedLink.Application.Interfaces.Services;
using MedLink.Domain.Entities;
using MedLink.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace MedLink.Infrastructure.Identity;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _storage;
    private readonly UserManager<ApplicationUser> _userManager;
    private static readonly Dictionary<string, string> AllowedTypes = new()
    {
        [".pdf"] = "application/pdf",
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png"
    };

    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

    public MedicalRecordService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IFileStorageService storage,
        UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _storage = storage;
        _userManager = userManager;
    }
    public async Task<ServiceResult<MedicalRecordDto>> AddRecordAsync(
        string nationalId, CreateMedicalRecordDto dto, CurrentUser doctor)
    {
        if (doctor.Role != Roles.Doctor && doctor.Role != Roles.Lab)
            return ServiceResult<MedicalRecordDto>.Fail(
                "للأطباء والمعامل فقط", ServiceError.Forbidden);

        if (doctor.Role == Roles.Lab && !LabAllowedRecordTypes.Contains(dto.Type))
            return ServiceResult<MedicalRecordDto>.Fail(
                "المعمل يضيف نتائج تحاليل أو أشعة أو رسم قلب فقط", ServiceError.Forbidden);
        if (doctor.HospitalId is null)
            return ServiceResult<MedicalRecordDto>.Fail(
                "حسابك غير مرتبط بمستشفى", ServiceError.Forbidden);

        var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.NationalId == nationalId);
        if (patient is null)
            return ServiceResult<MedicalRecordDto>.Fail("المريض غير موجود", ServiceError.NotFound);

        var hospital = await _unitOfWork.Hospitals.GetByIdAsync(doctor.HospitalId.Value);
        if (hospital is null)
            return ServiceResult<MedicalRecordDto>.Fail("المستشفى غير موجودة", ServiceError.NotFound);

        var record = _mapper.Map<MedicalRecord>(dto);
        record.PatientId = patient.Id;
        record.HospitalId = hospital.Id;          // من التوكن
        record.AddedByUserId = doctor.Id;         // من التوكن

        await _unitOfWork.MedicalRecords.AddAsync(record);
        await WriteLogAsync(patient.Id, doctor, "إضافة سجل طبي: " + dto.Title);
        await _unitOfWork.SaveChangesAsync();     // السجل واللوج مع بعض

        record.Hospital = hospital;
        return ServiceResult<MedicalRecordDto>.Success(_mapper.Map<MedicalRecordDto>(record));
    }

    public async Task<ServiceResult<EmergencySummaryDto>> UpdateSummaryAsync(
        string nationalId, UpdatePatientSummaryDto dto, CurrentUser doctor)
    {
        if (doctor.Role != Roles.Doctor)
            return ServiceResult<EmergencySummaryDto>.Fail("للأطباء فقط", ServiceError.Forbidden);

        var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.NationalId == nationalId);
        if (patient is null)
            return ServiceResult<EmergencySummaryDto>.Fail("المريض غير موجود", ServiceError.NotFound);

        _mapper.Map(dto, patient);
        _unitOfWork.Patients.Update(patient);
        await WriteLogAsync(patient.Id, doctor, "تحديث ملخص الطوارئ");
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<EmergencySummaryDto>.Success(
            _mapper.Map<EmergencySummaryDto>(patient));
    }
    public async Task<ServiceResult<MedicalRecordDto>> UploadFileAsync(
    Guid recordId, Stream content, string fileName, long length, CurrentUser doctor)
    {
        if (doctor.Role != Roles.Doctor)
            return ServiceResult<MedicalRecordDto>.Fail("للأطباء فقط", ServiceError.Forbidden);
        if (length <= 0)
            return ServiceResult<MedicalRecordDto>.Fail("الملف فاضي");

        if (length > MaxFileSize)
            return ServiceResult<MedicalRecordDto>.Fail("الحد الأقصى لحجم الملف 10 ميجا");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedTypes.ContainsKey(extension))
            return ServiceResult<MedicalRecordDto>.Fail("المسموح: PDF أو JPG أو PNG فقط");

        var records = await _unitOfWork.MedicalRecords.FindAsync(
            r => r.Id == recordId, r => r.Hospital);
        var record = records.FirstOrDefault();

        if (record is null)
            return ServiceResult<MedicalRecordDto>.Fail("السجل غير موجود", ServiceError.NotFound);

        // الدكتور يرفع على سجله هو بس
        if (record.AddedByUserId != doctor.Id)
            return ServiceResult<MedicalRecordDto>.Fail(
                "تقدر ترفع ملفات على السجلات اللي أضفتها بس", ServiceError.Forbidden);

        if (record.FilePath is not null)
            return ServiceResult<MedicalRecordDto>.Fail(
                "السجل ده فيه ملف بالفعل", ServiceError.Conflict);

        record.FilePath = await _storage.SaveAsync(content, extension);

        _unitOfWork.MedicalRecords.Update(record);
        await WriteLogAsync(record.PatientId, doctor, "رفع ملف على سجل: " + record.Title);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<MedicalRecordDto>.Success(_mapper.Map<MedicalRecordDto>(record));
    }

    public async Task<ServiceResult<FileDownloadDto>> DownloadFileAsync(
        Guid recordId, CurrentUser doctor)
    {
        if (doctor.Role != Roles.Doctor)
            return ServiceResult<FileDownloadDto>.Fail("للأطباء فقط", ServiceError.Forbidden);

        var record = await _unitOfWork.MedicalRecords.GetByIdAsync(recordId);
        if (record is null || record.FilePath is null)
            return ServiceResult<FileDownloadDto>.Fail("الملف غير موجود", ServiceError.NotFound);

        var stream = await _storage.OpenReadAsync(record.FilePath);
        if (stream is null)
            return ServiceResult<FileDownloadDto>.Fail("الملف غير موجود", ServiceError.NotFound);

        await WriteLogAsync(record.PatientId, doctor, "تحميل ملف سجل: " + record.Title);
        await _unitOfWork.SaveChangesAsync();

        var extension = Path.GetExtension(record.FilePath).ToLowerInvariant();

        return ServiceResult<FileDownloadDto>.Success(new FileDownloadDto
        {
            Content = stream,
            ContentType = AllowedTypes.GetValueOrDefault(extension, "application/octet-stream"),
            FileName = record.FilePath
        });
    }
    public async Task<ServiceResult<FileDownloadDto>> DownloadMyFileAsync(
    Guid recordId, CurrentUser patientUser)
    {
        if (patientUser.Role != Roles.Patient)
            return ServiceResult<FileDownloadDto>.Fail("للمرضى فقط", ServiceError.Forbidden);

        var user = await _userManager.FindByIdAsync(patientUser.Id);
        if (user is null)
            return ServiceResult<FileDownloadDto>.Fail("الحساب غير موجود", ServiceError.NotFound);

        var patient = await _unitOfWork.Patients.FirstOrDefaultAsync(p => p.NationalId == user.NationalId);
        if (patient is null)
            return ServiceResult<FileDownloadDto>.Fail("الملف الطبي غير موجود", ServiceError.NotFound);

        var record = await _unitOfWork.MedicalRecords.GetByIdAsync(recordId);

        // نفس الرسالة لو السجل مش موجود أو مش بتاعه (ما نكشفش وجوده)
        if (record is null || record.PatientId != patient.Id || record.FilePath is null)
            return ServiceResult<FileDownloadDto>.Fail("الملف غير موجود", ServiceError.NotFound);

        var stream = await _storage.OpenReadAsync(record.FilePath);
        if (stream is null)
            return ServiceResult<FileDownloadDto>.Fail("الملف غير موجود", ServiceError.NotFound);

        var extension = Path.GetExtension(record.FilePath).ToLowerInvariant();

        return ServiceResult<FileDownloadDto>.Success(new FileDownloadDto
        {
            Content = stream,
            ContentType = AllowedTypes.GetValueOrDefault(extension, "application/octet-stream"),
            FileName = record.FilePath
        });
    }
    private async Task WriteLogAsync(Guid patientId, CurrentUser user, string reason)
    {
        await _unitOfWork.AccessLogs.AddAsync(new AccessLog
        {
            PatientId = patientId,
            AccessedByUserId = user.Id,
            HospitalId = user.HospitalId,
            AccessType = AccessType.Normal,
            Reason = reason
        });
    }
    private static readonly RecordType[] LabAllowedRecordTypes =
    [RecordType.LabTest, RecordType.Radiology, RecordType.ECG];
}