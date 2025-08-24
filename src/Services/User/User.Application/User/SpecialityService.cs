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

public interface ISpecialityService
{
    Task<IEnumerable<SpecialityDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SpecialityDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SpecialityDto> CreateAsync(SpecialityDto specialityDto, CancellationToken cancellationToken = default);
    Task<SpecialityDto> UpdateAsync(Guid id, SpecialityDto specialityDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

public class SpecialityService : ISpecialityService
{
    private readonly IApplicationDbContext _context;

    public SpecialityService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SpecialityDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var specialities = await _context.Specialitys
            .Select(s => new SpecialityDto
            {
                Id = s.Id.Value,
                LatinName = s.LatinName,
                LocalName = s.LocalName
            })
            .ToListAsync(cancellationToken);

        return specialities;
    }

    public async Task<SpecialityDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var speciality = await _context.Specialitys
            .FirstOrDefaultAsync(s => s.Id.Value == id, cancellationToken);

        if (speciality == null)
            return null;

        return new SpecialityDto
        {
            Id = speciality.Id.Value,
            LatinName = speciality.LatinName,
            LocalName = speciality.LocalName
        };
    }

    public async Task<SpecialityDto> CreateAsync(SpecialityDto specialityDto, CancellationToken cancellationToken = default)
    {
        var speciality = new Speciality(
            SpecialityId.Create(),
            specialityDto.LatinName,
            specialityDto.LocalName);

        _context.Specialitys.Add(speciality);
        await _context.SaveChangesAsync(cancellationToken);

        return new SpecialityDto
        {
            Id = speciality.Id.Value,
            LatinName = speciality.LatinName,
            LocalName = speciality.LocalName
        };
    }

    public async Task<SpecialityDto> UpdateAsync(Guid id, SpecialityDto specialityDto, CancellationToken cancellationToken = default)
    {
        var speciality = await _context.Specialitys
            .FirstOrDefaultAsync(s => s.Id.Value == id, cancellationToken);

        if (speciality == null)
            throw new ArgumentException($"Speciality with ID {id} not found.");

        // Create new speciality with updated values
        var updatedSpeciality = new Speciality(
            speciality.Id,
            specialityDto.LatinName,
            specialityDto.LocalName);

        _context.Specialitys.Update(updatedSpeciality);
        await _context.SaveChangesAsync(cancellationToken);

        return new SpecialityDto
        {
            Id = updatedSpeciality.Id.Value,
            LatinName = updatedSpeciality.LatinName,
            LocalName = updatedSpeciality.LocalName
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var speciality = await _context.Specialitys
            .FirstOrDefaultAsync(s => s.Id.Value == id, cancellationToken);

        if (speciality != null)
        {
            _context.Specialitys.Remove(speciality);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Specialitys
            .AnyAsync(s => s.Id.Value == id, cancellationToken);
    }
}

