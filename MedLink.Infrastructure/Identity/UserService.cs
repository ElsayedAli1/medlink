using MedLink.Application.Common;
using MedLink.Application.Constants;
using MedLink.Application.DTOs.Users;
using MedLink.Application.Interfaces.Repositories;
using MedLink.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace MedLink.Infrastructure.Identity;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<UserDto>> CreateStaffAsync(CreateStaffDto dto, CurrentUser currentUser)
    {
        // 1) مين يقدر يعمل أنهي دور؟
        var allowedRoles = currentUser.Role switch
        {
            Roles.Admin => new[] { Roles.HospitalAdmin },
            Roles.HospitalAdmin => new[] { Roles.Doctor, Roles.Receptionist, Roles.Lab },
            _ => Array.Empty<string>()
        };

        if (!allowedRoles.Contains(dto.Role))
            return ServiceResult<UserDto>.Fail(
                "غير مسموح لك بإنشاء هذا الدور", ServiceError.Forbidden);

        // 2) تحديد المستشفى
        Guid hospitalId;
        if (currentUser.Role == Roles.Admin)
        {
            if (dto.HospitalId is null)
                return ServiceResult<UserDto>.Fail("لازم تحدد المستشفى (HospitalId)");
            hospitalId = dto.HospitalId.Value;
        }
        else
        {
            if (currentUser.HospitalId is null)
                return ServiceResult<UserDto>.Fail(
                    "حسابك غير مرتبط بمستشفى", ServiceError.Forbidden);
            hospitalId = currentUser.HospitalId.Value;   // من التوكن، مش من الطلب
        }

        // 3) المستشفى موجودة؟
        var hospital = await _unitOfWork.Hospitals.GetByIdAsync(hospitalId);
        if (hospital is null)
            return ServiceResult<UserDto>.Fail("المستشفى غير موجودة", ServiceError.NotFound);

        // 4) الرقم القومي أو الإيميل مكرر؟
        if (await _userManager.FindByNameAsync(dto.NationalId) is not null)
            return ServiceResult<UserDto>.Fail("الرقم القومي مسجّل بالفعل", ServiceError.Conflict);

        if (await _userManager.FindByEmailAsync(dto.Email) is not null)
            return ServiceResult<UserDto>.Fail("الإيميل مسجّل بالفعل", ServiceError.Conflict);

        // 5) إنشاء الحساب
        var user = new ApplicationUser
        {
            UserName = dto.NationalId,
            Email = dto.Email,
            FullName = dto.FullName,
            NationalId = dto.NationalId,
            HospitalId = hospitalId,
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return ServiceResult<UserDto>.Fail(
                string.Join(" | ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, dto.Role);

        return ServiceResult<UserDto>.Success(new UserDto
        {
            Id = user.Id,
            NationalId = user.NationalId,
            FullName = user.FullName,
            Email = user.Email!,
            Role = dto.Role,
            HospitalId = user.HospitalId,
            IsActive = user.IsActive
        });
    }
    public async Task<ServiceResult<IReadOnlyList<UserDto>>> GetStaffAsync(CurrentUser currentUser)
    {
        // مين يشوف أنهي أدوار؟ (نفس جدول إنشاء الحسابات)
        var roles = currentUser.Role switch
        {
            Roles.Admin => new[] { Roles.HospitalAdmin },
            Roles.HospitalAdmin => new[] { Roles.Doctor, Roles.Receptionist, Roles.Lab },
            _ => Array.Empty<string>()
        };

        if (roles.Length == 0)
            return ServiceResult<IReadOnlyList<UserDto>>.Fail("غير مسموح", ServiceError.Forbidden);

        if (currentUser.Role == Roles.HospitalAdmin && currentUser.HospitalId is null)
            return ServiceResult<IReadOnlyList<UserDto>>.Fail(
                "حسابك غير مرتبط بمستشفى", ServiceError.Forbidden);

        var hospitals = (await _unitOfWork.Hospitals.GetAllAsync())
            .ToDictionary(h => h.Id, h => h.Name);

        var result = new List<UserDto>();

        foreach (var role in roles)
        {
            var users = await _userManager.GetUsersInRoleAsync(role);

            foreach (var u in users)
            {
                // مدير المستشفى يشوف مستشفاه بس (من التوكن)
                if (currentUser.Role == Roles.HospitalAdmin && u.HospitalId != currentUser.HospitalId)
                    continue;

                result.Add(new UserDto
                {
                    Id = u.Id,
                    NationalId = u.NationalId,
                    FullName = u.FullName,
                    Email = u.Email ?? string.Empty,
                    Role = role,
                    HospitalId = u.HospitalId,
                    HospitalName = u.HospitalId.HasValue
                        ? hospitals.GetValueOrDefault(u.HospitalId.Value)
                        : null,
                    IsActive = u.IsActive
                });
            }
        }

        return ServiceResult<IReadOnlyList<UserDto>>.Success(
            result.OrderBy(x => x.FullName).ToList());
    }
    public async Task<ServiceResult<UserDto>> SetActiveAsync(
    string userId, bool isActive, CurrentUser currentUser)
    {
        // الأدوار اللي يقدر يتحكم فيها (نفس جدول الإنشاء)
        var manageable = currentUser.Role switch
        {
            Roles.Admin => new[] { Roles.HospitalAdmin },
            Roles.HospitalAdmin => new[] { Roles.Doctor, Roles.Receptionist, Roles.Lab },
            _ => Array.Empty<string>()
        };

        if (manageable.Length == 0)
            return ServiceResult<UserDto>.Fail("غير مسموح", ServiceError.Forbidden);

        if (userId == currentUser.Id)
            return ServiceResult<UserDto>.Fail("لا يمكنك إيقاف حسابك بنفسك");

        const string notFound = "الحساب غير موجود";

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return ServiceResult<UserDto>.Fail(notFound, ServiceError.NotFound);

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault(r => manageable.Contains(r));

        // مش من الأدوار اللي تقدر تتحكم فيها
        if (role is null)
            return ServiceResult<UserDto>.Fail(notFound, ServiceError.NotFound);

        // مدير المستشفى: مستشفاه بس (من التوكن)
        if (currentUser.Role == Roles.HospitalAdmin && user.HospitalId != currentUser.HospitalId)
            return ServiceResult<UserDto>.Fail(notFound, ServiceError.NotFound);

        user.IsActive = isActive;
        var update = await _userManager.UpdateAsync(user);
        if (!update.Succeeded)
            return ServiceResult<UserDto>.Fail(
                string.Join(" | ", update.Errors.Select(e => e.Description)));

        string? hospitalName = null;
        if (user.HospitalId.HasValue)
            hospitalName = (await _unitOfWork.Hospitals.GetByIdAsync(user.HospitalId.Value))?.Name;

        return ServiceResult<UserDto>.Success(new UserDto
        {
            Id = user.Id,
            NationalId = user.NationalId,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = role,
            HospitalId = user.HospitalId,
            HospitalName = hospitalName,
            IsActive = user.IsActive
        });
    }
}