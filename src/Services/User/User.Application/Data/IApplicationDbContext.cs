using Microsoft.EntityFrameworkCore;
using User.Domain.Models;

namespace User.Application.Data;

public interface IApplicationDbContext
{
    DbSet<StaffUser> StaffUsers { get; }
    DbSet<Department> Departments { get; }
    DbSet<Job> Jobs { get; }
    DbSet<Speciality> Specialitys { get; }
    DbSet<Degree> Degrees { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
