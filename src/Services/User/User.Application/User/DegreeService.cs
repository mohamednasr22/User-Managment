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

public interface IDegreeService
{
    Task<IEnumerable<DegreeDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DegreeDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DegreeDto> CreateAsync(DegreeDto degreeDto, CancellationToken cancellationToken = default);
    Task<DegreeDto> UpdateAsync(Guid id, DegreeDto degreeDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

public class DegreeService : IDegreeService
{
    private readonly IApplicationDbContext _context;

    public DegreeService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DegreeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var degrees = await _context.Degrees
            .Select(d => new DegreeDto
            {
                Id = d.Id.Value,
                LatinName = d.LatinName,
                LocalName = d.LocalName
            })
            .ToListAsync(cancellationToken);

        return degrees;
    }

    public async Task<DegreeDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var degree = await _context.Degrees
            .FirstOrDefaultAsync(d => d.Id.Value == id, cancellationToken);

        if (degree == null)
            return null;

        return new DegreeDto
        {
            Id = degree.Id.Value,
            LatinName = degree.LatinName,
            LocalName = degree.LocalName
        };
    }

    public async Task<DegreeDto> CreateAsync(DegreeDto degreeDto, CancellationToken cancellationToken = default)
    {
        var degree = new Degree(
            DegreeId.Create(),
            degreeDto.LatinName,
            degreeDto.LocalName);

        _context.Degrees.Add(degree);
        await _context.SaveChangesAsync(cancellationToken);

        return new DegreeDto
        {
            Id = degree.Id.Value,
            LatinName = degree.LatinName,
            LocalName = degree.LocalName
        };
    }

    public async Task<DegreeDto> UpdateAsync(Guid id, DegreeDto degreeDto, CancellationToken cancellationToken = default)
    {
        var degree = await _context.Degrees
            .FirstOrDefaultAsync(d => d.Id.Value == id, cancellationToken);

        if (degree == null)
            throw new ArgumentException($"Degree with ID {id} not found.");

        // Create new degree with updated values
        var updatedDegree = new Degree(
            degree.Id,
            degreeDto.LatinName,
            degreeDto.LocalName);

        _context.Degrees.Update(updatedDegree);
        await _context.SaveChangesAsync(cancellationToken);

        return new DegreeDto
        {
            Id = updatedDegree.Id.Value,
            LatinName = updatedDegree.LatinName,
            LocalName = updatedDegree.LocalName
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var degree = await _context.Degrees
            .FirstOrDefaultAsync(d => d.Id.Value == id, cancellationToken);

        if (degree != null)
        {
            _context.Degrees.Remove(degree);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Degrees
            .AnyAsync(d => d.Id.Value == id, cancellationToken);
    }
}

