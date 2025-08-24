using Microsoft.EntityFrameworkCore;
using User.Domain.Models;
using User.Application.Data;

namespace User.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<StaffUser> StaffUsers { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<Speciality> Specialitys { get; set; }
    public DbSet<Degree> Degrees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure StaffUser entity
        modelBuilder.Entity<StaffUser>(entity =>
        {
            entity.ToTable("StaffUsers");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Nationality).HasMaxLength(100);
            
            // Configure value objects
            entity.OwnsOne(e => e.Email, email =>
            {
                email.Property(e => e.Value).HasColumnName("Email").HasMaxLength(255);
                email.Property(e => e.IsConfidential).HasColumnName("EmailConfidential");
            });

            entity.OwnsOne(e => e.Mobile, mobile =>
            {
                mobile.Property(e => e.Number).HasColumnName("MobileNumber").HasMaxLength(20);
                mobile.Property(e => e.IsConfidential).HasColumnName("MobileConfidential");
            });

            entity.OwnsOne(e => e.Address, address =>
            {
                address.Property(e => e.Line1).HasColumnName("AddressLine1").HasMaxLength(255);
                address.Property(e => e.Line2).HasColumnName("AddressLine2").HasMaxLength(255);
                address.Property(e => e.City).HasColumnName("City").HasMaxLength(100);
                address.Property(e => e.State).HasColumnName("State").HasMaxLength(100);
                address.Property(e => e.Country).HasColumnName("Country").HasMaxLength(100);
                address.Property(e => e.PostalCode).HasColumnName("PostalCode").HasMaxLength(20);
            });

            entity.OwnsOne(e => e.NationalId, nationalId =>
            {
                nationalId.Property(e => e.Number).HasColumnName("NationalIdNumber").HasMaxLength(50);
                nationalId.Property(e => e.Type).HasColumnName("NationalIdType");
                nationalId.Property(e => e.ExpiryDate).HasColumnName("NationalIdExpiryDate");
            });

            entity.OwnsOne(e => e.Degree, degree =>
            {
                degree.Property(e => e.Id).HasColumnName("DegreeId");
                degree.Property(e => e.LatinName).HasColumnName("DegreeLatinName").HasMaxLength(255);
                degree.Property(e => e.LocalName).HasColumnName("DegreeLocalName").HasMaxLength(255);
            });

            entity.OwnsOne(e => e.PinCode, pinCode =>
            {
                pinCode.Property(e => e.Value).HasColumnName("PinCode").HasMaxLength(10);
            });

            entity.OwnsOne(e => e.UploadImage, image =>
            {
                image.Property(e => e.Url).HasColumnName("UploadImageUrl").HasMaxLength(500);
            });

            entity.OwnsOne(e => e.Bls, bls =>
            {
                bls.Property(e => e.HasCertification).HasColumnName("HasBls");
                bls.Property(e => e.ExpiryDate).HasColumnName("BlsExpiryDate");
            });

            entity.OwnsOne(e => e.License, license =>
            {
                license.Property(e => e.StatusCode).HasColumnName("LicenseStatusCode").HasMaxLength(50);
                license.Property(e => e.IssuedDate).HasColumnName("LicenseIssuedDate");
            });

            entity.OwnsOne(e => e.SchsStatus, schs =>
            {
                schs.Property(e => e.IsIssued).HasColumnName("IsSchsIssued");
                schs.Property(e => e.IsMultiSession).HasColumnName("IsMultiSession");
            });

            entity.OwnsOne(e => e.ActiveStatus, status =>
            {
                status.Property(e => e.IsActive).HasColumnName("IsActive");
            });

            entity.OwnsOne(e => e.EndOfContract, contract =>
            {
                contract.Property(e => e.Value).HasColumnName("EndOfContract");
            });

            // Configure relationships
            entity.OwnsOne(e => e.Department, dept =>
            {
                dept.Property(e => e.Id).HasColumnName("DepartmentId");
                dept.Property(e => e.LatinName).HasColumnName("DepartmentLatinName").HasMaxLength(255);
                dept.Property(e => e.LocalName).HasColumnName("DepartmentLocalName").HasMaxLength(255);
            });

            entity.OwnsOne(e => e.Job, job =>
            {
                job.Property(e => e.Id).HasColumnName("JobId");
                job.Property(e => e.LatinName).HasColumnName("JobLatinName").HasMaxLength(255);
                job.Property(e => e.LocalName).HasColumnName("JobLocalName").HasMaxLength(255);
            });

            entity.OwnsOne(e => e.Speciality, spec =>
            {
                spec.Property(e => e.Id).HasColumnName("SpecialityId");
                spec.Property(e => e.LatinName).HasColumnName("SpecialityLatinName").HasMaxLength(255);
                spec.Property(e => e.LocalName).HasColumnName("SpecialityLocalName").HasMaxLength(255);
            });

            // Indexes
            entity.HasIndex(e => e.UserId).IsUnique();
            entity.HasIndex(e => e.Email.Value).IsUnique();
        });

        // Configure Department entity
        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Departments");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id).HasConversion(
                id => id.Value,
                value => new User.Domain.ValueObjects.DepartmentId(value));
            
            entity.Property(e => e.LatinName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.LocalName).IsRequired().HasMaxLength(255);
            
            entity.HasIndex(e => e.LatinName).IsUnique();
        });

        // Configure Job entity
        modelBuilder.Entity<Job>(entity =>
        {
            entity.ToTable("Jobs");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id).HasConversion(
                id => id.Value,
                value => new User.Domain.ValueObjects.JobId(value));
            
            entity.Property(e => e.LatinName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.LocalName).IsRequired().HasMaxLength(255);
            
            entity.HasIndex(e => e.LatinName).IsUnique();
        });

        // Configure Speciality entity
        modelBuilder.Entity<Speciality>(entity =>
        {
            entity.ToTable("Specialities");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id).HasConversion(
                id => id.Value,
                value => new User.Domain.ValueObjects.SpecialityId(value));
            
            entity.Property(e => e.LatinName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.LocalName).IsRequired().HasMaxLength(255);
            
            entity.HasIndex(e => e.LatinName).IsUnique();
        });

        // Configure Degree entity
        modelBuilder.Entity<Degree>(entity =>
        {
            entity.ToTable("Degrees");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id).HasConversion(
                id => id.Value,
                value => new User.Domain.ValueObjects.DegreeId(value));
            
            entity.Property(e => e.LatinName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.LocalName).IsRequired().HasMaxLength(255);
            
            entity.HasIndex(e => e.LatinName).IsUnique();
        });
    }
}
