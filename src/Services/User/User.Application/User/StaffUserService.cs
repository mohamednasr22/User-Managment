using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using User.Application.Data;
using User.Application.Dtos;
using User.Domain.Models;
using User.Domain.ValueObjects;

namespace User.Application.User;

public interface IStaffUserService
{
    Task<IEnumerable<StaffUserDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<StaffUserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<StaffUserDto?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<StaffUserDto> CreateAsync(CreateStaffUserDto createDto, CancellationToken cancellationToken = default);
    Task<StaffUserDto> UpdateAsync(Guid id, CreateStaffUserDto updateDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUserIdAsync(string userId, CancellationToken cancellationToken = default);
}

public class StaffUserService : IStaffUserService
{
    private readonly IApplicationDbContext _context;

    public StaffUserService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StaffUserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var staffUsers = await _context.StaffUsers
            .Include(s => s.Department)
            .Include(s => s.Job)
            .Include(s => s.Speciality)
            .Include(s => s.Degree)
            .Select(s => MapToDto(s))
            .ToListAsync(cancellationToken);

        return staffUsers;
    }

    public async Task<StaffUserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var staffUser = await _context.StaffUsers
            .Include(s => s.Department)
            .Include(s => s.Job)
            .Include(s => s.Speciality)
            .Include(s => s.Degree)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        return staffUser != null ? MapToDto(staffUser) : null;
    }

    public async Task<StaffUserDto?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var staffUser = await _context.StaffUsers
            .Include(s => s.Department)
            .Include(s => s.Job)
            .Include(s => s.Speciality)
            .Include(s => s.Degree)
            .FirstOrDefaultAsync(s => s.UserId.Value == userId, cancellationToken);

        return staffUser != null ? MapToDto(staffUser) : null;
    }

    public async Task<StaffUserDto> CreateAsync(CreateStaffUserDto createDto, CancellationToken cancellationToken = default)
    {
        // Validate related entities exist
        Department? department = null;
        Job? job = null;
        Speciality? speciality = null;
        Degree? degree = null;

        if (createDto.DepartmentId.HasValue)
        {
            department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id.Value == createDto.DepartmentId.Value, cancellationToken);
            
        }

        if (createDto.JobId.HasValue)
        {
            job = await _context.Jobs
                .FirstOrDefaultAsync(j => j.Id.Value == createDto.JobId.Value, cancellationToken);
            if (job == null)
                throw new ArgumentException($"Job with ID {createDto.JobId} not found.");
        }

        if (createDto.SpecialityId.HasValue)
        {
            speciality = await _context.Specialitys
                .FirstOrDefaultAsync(s => s.Id.Value == createDto.SpecialityId.Value, cancellationToken);
            if (speciality == null)
                throw new ArgumentException($"Speciality with ID {createDto.SpecialityId} not found.");
        }

        if (createDto.DegreeId.HasValue)
        {
            degree = await _context.Degrees
                .FirstOrDefaultAsync(d => d.Id.Value == createDto.DegreeId.Value, cancellationToken);
          
        }

        // Create value objects
        var userId = new UserId(createDto.UserId);
        var passwordHash = new PasswordHash(createDto.Password);
        var nationality = new Nationality(createDto.Nationality);
        var activeStatus = createDto.IsActive;
        var bls =  createDto.BlsExpiryDate;
        var license = new LicenseInfo(
            createDto.LicenseStatusCode ?? string.Empty, 
            createDto.LicenseIssuedDate ,
            createDto.LicenseExpiredDate );
        var schs = createDto.schs;
        var endOfContract =createDto.EndOfContract;

        // Create optional value objects
        Email? email = null;
        if (!string.IsNullOrWhiteSpace(createDto.Email))
        {
            email = new Email(createDto.Email, createDto.EmailConfidential);
        }

        PhoneNumber? mobile = null;
        if (!string.IsNullOrWhiteSpace(createDto.MobileNumber))
        {
            mobile = new PhoneNumber(createDto.MobileNumber, createDto.MobileConfidential);
        }

        Address? address = null;
        if (!string.IsNullOrWhiteSpace(createDto.AddressLine1) || !string.IsNullOrWhiteSpace(createDto.City))
        {
            address = new Address(
                createDto.AddressLine1 ?? string.Empty,
                createDto.AddressLine2,
                createDto.City ?? string.Empty,
                createDto.State,
                createDto.Country ?? string.Empty,
                createDto.PostalCode);
        }

        NationalId? nationalId = null;
        if (!string.IsNullOrWhiteSpace(createDto.NationalIdNumber))
        {
            nationalId = new NationalId(
                createDto.NationalIdNumber,
                createDto.NationalIdType ?? Domain.Enums.NationalIdType.Unknown,
                createDto.NationalIdExpiryDate);
        }

        int pinCode;
        if (!string.IsNullOrWhiteSpace(createDto.PinCode))
        {
            pinCode = new PinCode(createDto.PinCode);
        }

        ImageResource? uploadImage = null;
        if (!string.IsNullOrWhiteSpace(createDto.UploadImageUrl))
        {
            uploadImage = new ImageResource(createDto.UploadImageUrl);
        }

        // Create staff user
        var staffUser = StaffUser.Create(
            userId,
            passwordHash,
            uploadImage,
            degree,
            pinCode,
            nationalId,
            nationality,
            address,
            activeStatus,
            bls,
            email,
            mobile,
            endOfContract,
            license,
            schs,
            createDto.Gender,
            department,
            job,
            speciality);

        _context.StaffUsers.Add(staffUser);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(staffUser);
    }

    public async Task<StaffUserDto> UpdateAsync(Guid id, CreateStaffUserDto updateDto, CancellationToken cancellationToken = default)
    {
        var existingStaffUser = await _context.StaffUsers
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (existingStaffUser == null)
            throw new ArgumentException($"StaffUser with ID {id} not found.");

        // For now, we'll delete and recreate the entity since StaffUser is immutable
        // In a real application, you might want to add update methods to the domain model
        _context.StaffUsers.Remove(existingStaffUser);
        await _context.SaveChangesAsync(cancellationToken);

        // Create new staff user with updated data
        return await CreateAsync(updateDto, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var staffUser = await _context.StaffUsers
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (staffUser != null)
        {
            _context.StaffUsers.Remove(staffUser);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.StaffUsers
            .AnyAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _context.StaffUsers
            .AnyAsync(s => s.UserId.Value == userId, cancellationToken);
    }

    private static StaffUserDto MapToDto(StaffUser staffUser)
    {
        return new StaffUserDto
        {
            Id = staffUser.Id,
            UserId = staffUser.UserId.Value,
            Email = staffUser.Email?.Value,
            EmailConfidential = staffUser.Email?.IsConfidential ?? false,
            MobileNumber = staffUser.Mobile?.Number,
            MobileConfidential = staffUser.Mobile?.IsConfidential ?? false,
            AddressLine1 = staffUser.Address?.Line1,
            AddressLine2 = staffUser.Address?.Line2,
            City = staffUser.Address?.City,
            State = staffUser.Address?.State,
            Country = staffUser.Address?.Country,
            PostalCode = staffUser.Address?.PostalCode,
            NationalIdNumber = staffUser.NationalId?.Number,
            NationalIdType = staffUser.NationalId?.Type,
            NationalIdExpiryDate = staffUser.NationalId?.ExpiryDate,
            Nationality = staffUser.Nationality.Value,
            PinCode = staffUser.PinCode,
            UploadImageUrl = staffUser.UploadImage?.Url,
            HasBls = staffUser.Bls.HasCertification,
            BlsExpiryDate = staffUser.Bls.ExpiryDate,
            LicenseStatusCode = staffUser.License.StatusCode,
            LicenseIssuedDate = staffUser.License.IssuedDate,
            IsSchsIssued = staffUser.SchsStatus.IsIssued,
            IsMultiSession = staffUser.SchsStatus.IsMultiSession,
            IsActive = staffUser.ActiveStatus,
            EndOfContract = staffUser.EndOfContract,
            Gender = staffUser.Gender,
            Department = staffUser.Department != null ? new DepartmentDto
            {
                Id = staffUser.Department.Id.Value,
                LatinName = staffUser.Department.LatinName,
                LocalName = staffUser.Department.LocalName
            } : null,
            Job = staffUser.Job != null ? new JobDto
            {
                Id = staffUser.Job.Id.Value,
                LatinName = staffUser.Job.LatinName,
                LocalName = staffUser.Job.LocalName
            } : null,
            Speciality = staffUser.Speciality != null ? new SpecialityDto
            {
                Id = staffUser.Speciality.Id.Value,
                LatinName = staffUser.Speciality.LatinName,
                LocalName = staffUser.Speciality.LocalName
            } : null,
            Degree = staffUser.Degree != null ? new DegreeDto
            {
                Id = staffUser.Degree.Id.Value,
                LatinName = staffUser.Degree.LatinName,
                LocalName = staffUser.Degree.LocalName
            } : null
        };
    }
}

