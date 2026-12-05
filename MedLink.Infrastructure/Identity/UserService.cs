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
}