using System;
using User.Domain.Enums;

namespace User.Application.Dtos;

public class StaffUserDto
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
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
    public DateTime? NationalIdExpiryDate { get; set; }
    public string Nationality { get; set; } = string.Empty;
    public string? PinCode { get; set; }
    public string? UploadImageUrl { get; set; }
    public bool HasBls { get; set; }
    public DateTime? BlsExpiryDate { get; set; }
    public string? LicenseStatusCode { get; set; }
    public DateTime? LicenseIssuedDate { get; set; }
    public bool IsSchsIssued { get; set; }
    public bool IsMultiSession { get; set; }
    public bool IsActive { get; set; }
    public DateTime EndOfContract { get; set; }
    public Gender Gender { get; set; }
    
    // Related entities
    public DepartmentDto? Department { get; set; }
    public JobDto? Job { get; set; }
    public SpecialityDto? Speciality { get; set; }
    public DegreeDto? Degree { get; set; }
}

