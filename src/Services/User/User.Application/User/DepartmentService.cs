using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using User.Application.Data;
using User.Application.Dtos;
using User.Domain.Models;
using User.Domain.ValueObjects;

namespace User.Application.User;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DepartmentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DepartmentDto> CreateAsync(DepartmentDto departmentDto, CancellationToken cancellationToken = default);
    Task<DepartmentDto> UpdateAsync(Guid id, DepartmentDto departmentDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

public class DepartmentService : IDepartmentService
{
    private readonly IApplicationDbContext _context;

    public DepartmentService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var departments = await _context.Departments
            .Select(d => new DepartmentDto
            {
                Id = d.Id.Value,
                LatinName = d.LatinName,
                LocalName = d.LocalName
            })
            .ToListAsync(cancellationToken);

        return departments;
    }

    public async Task<DepartmentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id.Value == id, cancellationToken);

        if (department == null)
            return null;

        return new DepartmentDto
        {
            Id = department.Id.Value,
            LatinName = department.LatinName,
            LocalName = department.LocalName
        };
    }

    public async Task<DepartmentDto> CreateAsync(DepartmentDto departmentDto, CancellationToken cancellationToken = default)
    {
        var department = new Department(
            DepartmentId.Create(),
            departmentDto.LatinName,
            departmentDto.LocalName);

        _context.Departments.Add(department);
        await _context.SaveChangesAsync(cancellationToken);

        return new DepartmentDto
        {
            Id = department.Id.Value,
            LatinName = department.LatinName,
            LocalName = department.LocalName
        };
    }

    public async Task<DepartmentDto> UpdateAsync(Guid id, DepartmentDto departmentDto, CancellationToken cancellationToken = default)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id.Value == id, cancellationToken);

        if (department == null)
            throw new ArgumentException($"Department with ID {id} not found.");

        // Create new department with updated values
        var updatedDepartment = new Department(
            department.Id,
            departmentDto.LatinName,
            departmentDto.LocalName);

        _context.Departments.Update(updatedDepartment);
        await _context.SaveChangesAsync(cancellationToken);

        return new DepartmentDto
        {
            Id = updatedDepartment.Id.Value,
            LatinName = updatedDepartment.LatinName,
            LocalName = updatedDepartment.LocalName
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id.Value == id, cancellationToken);

        if (department != null)
        {
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Departments
            .AnyAsync(d => d.Id.Value == id, cancellationToken);
    }
}

