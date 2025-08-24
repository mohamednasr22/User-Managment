using System;
using User.Domain.Enums;

namespace User.Application.Dtos;

public class CreateStaffUserDto
{
    public string UserId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool EmailConfidential { get; set; }
    public string? MobileNumber { get; set; }
    public bool MobileConfidential { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? NationalIdNumber { get; set; }
    public NationalIdType? NationalIdType { get; set; }
    public DateOnly? NationalIdExpiryDate { get; set; }
    public string Nationality { get; set; } = string.Empty;
    public string? PinCode { get; set; }
    public string? UploadImageUrl { get; set; }
    public bool HasBls { get; set; }
    public DateOnly? BlsExpiryDate { get; set; }
    public string? LicenseStatusCode { get; set; }
    public DateOnly? LicenseIssuedDate { get; set; }
    public DateOnly? LicenseExpiredDate { get; set; }
    public string schs { get; set; }
    public bool IsMultiSession { get; set; }
    public bool IsActive { get; set; }
    public DateOnly? EndOfContract { get; set; }
    public Gender Gender { get; set; }
    
    // Related entity IDs
    public Guid? DepartmentId { get; set; }
    public Guid? JobId { get; set; }
    public Guid? SpecialityId { get; set; }
    public Guid? DegreeId { get; set; }
}

