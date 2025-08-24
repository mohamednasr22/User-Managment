using System;
using User.Domain.Abstractions;
using User.Domain.Enums;
using User.Domain.Events;
using User.Domain.ValueObjects;
using User.Domain.Models;

namespace User.Domain.Models;

public sealed class StaffUser : AggregateRoot
{
    private StaffUser(
        UserId userId,
        string? lName1,
        string? lName2,
        string? lName3,
        string? lName4,
        string? aName1,
        string? aName2,
        string? aName3,
        string? aName4,
        PasswordHash passwordHash,
        ImageResource? uploadImage,
        Degree? degree,
        int pinCode,
        NationalId? nationalId,
        Nationality nationality,
        Address? address,
        bool active,
        BlsCertification bls,
        Email? email,
        PhoneNumber? mobile,
        DateOnly? endOfContract,
        LicenseInfo license,
        string SCHS,
        Gender gender,
        Department? department,
        Job? job,
        Speciality? speciality
        )
    {
        UserId = userId;
        PasswordHash = passwordHash;
        UploadImage = uploadImage;
        Degree = degree;
        PinCode = pinCode;
        NationalId = nationalId;
        Nationality = nationality;
        Address = address;
        Active = active;
        Bls = bls;
        Email = email;
        Mobile = mobile;
        EndOfContract = endOfContract;
        License = license;
        SCHS = SCHS;
        Gender = gender;
        Department = department;
        Job = job;
        Speciality = speciality;

        LName1 = lName1;
        LName2 = lName2;
        LName3 = lName3;
        LName4 = lName4;
        AName1 = aName1;
        AName2 = aName2;
        AName3 = aName3;
        AName4 = aName4;

        FullLatinName = string.Join(" ", new[] { AName1, AName2, AName3, AName4 }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

        FullLocalName = string.Join(" ", new[] { LName1, LName2, LName3, LName4 }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

        AddDomainEvent(new StaffUserCreated(Id));
    }

    public static StaffUser Create(
        UserId userId,
        PasswordHash passwordHash,
        ImageResource? uploadImage,
        Degree? degree,
        int pinCode,
        NationalId? nationalId,
        Nationality nationality,
        Address? address,
        bool active,
        BlsCertification bls,
        Email? email,
        PhoneNumber? mobile,
        DateOnly? endOfContract,
        LicenseInfo license,
        string SCHS,
        Gender gender,
        Department? department,
        Job? job,
        Speciality? speciality,
        string? lName1,
        string? lName2,
        string? lName3,
        string? lName4,
        string? aName1,
        string? aName2,
        string? aName3,
        string? aName4)
    {
        if (userId is null) throw new ArgumentNullException(nameof(userId));
        if (passwordHash is null) throw new ArgumentNullException(nameof(passwordHash));
        if (nationality is null) throw new ArgumentNullException(nameof(nationality));
        if (bls is null) throw new ArgumentNullException(nameof(bls));
        if (license is null) throw new ArgumentNullException(nameof(license));
        if (SCHS is null) throw new ArgumentNullException(nameof(SCHS));
        if (endOfContract is null) throw new ArgumentNullException(nameof(endOfContract));

        return new StaffUser(
            userId,
            lName1,
            lName2,
            lName3,
            lName4,
            aName1,
            aName2,
            aName3,
            aName4,
            passwordHash,
            uploadImage,
            degree,
            pinCode,
            nationalId,
            nationality,
            address,
            active,
            bls,
            email,
            mobile,
            endOfContract,
            license,
            SCHS,
            gender,
            department,
            job,
            speciality);
    }

    // 🔹 New name properties (above the old domain props)
    public string? LName1 { get; private set; }
    public string? LName2 { get; private set; }
    public string? LName3 { get; private set; }
    public string? LName4 { get; private set; }
    public string? AName1 { get; private set; }
    public string? AName2 { get; private set; }
    public string? AName3 { get; private set; }
    public string? AName4 { get; private set; }
    public string FullLatinName { get; private set; }
    public string FullLocalName { get; private set; }

    // 🔹 Existing domain properties
    public UserId UserId { get; private set; }
    public PasswordHash PasswordHash { get; private set; }
    public ImageResource? UploadImage { get; private set; }
    public Degree? Degree { get; private set; }
    public int PinCode { get; private set; }
    public NationalId? NationalId { get; private set; }
    public Nationality Nationality { get; private set; }
    public Address? Address { get; private set; }
    public bool Active { get; private set; }
    public BlsCertification Bls { get; private set; }
    public Email? Email { get; private set; }
    public PhoneNumber? Mobile { get; private set; }
    public DateOnly? EndOfContract { get; set; }
    public LicenseInfo License { get; private set; }
    public string SCHS { get; private set; }
    public Gender Gender { get; private set; }
    public Department? Department { get; private set; }
    public Job? Job { get; private set; }
    public Speciality? Speciality { get; private set; }
}
