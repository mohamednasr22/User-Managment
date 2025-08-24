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

public interface IJobService
{
    Task<IEnumerable<JobDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<JobDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<JobDto> CreateAsync(JobDto jobDto, CancellationToken cancellationToken = default);
    Task<JobDto> UpdateAsync(Guid id, JobDto jobDto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

public class JobService : IJobService
{
    private readonly IApplicationDbContext _context;

    public JobService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<JobDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var jobs = await _context.Jobs
            .Select(j => new JobDto
            {
                Id = j.Id.Value,
                LatinName = j.LatinName,
                LocalName = j.LocalName
            })
            .ToListAsync(cancellationToken);

        return jobs;
    }

    public async Task<JobDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await _context.Jobs
            .FirstOrDefaultAsync(j => j.Id.Value == id, cancellationToken);

        if (job == null)
            return null;

        return new JobDto
        {
            Id = job.Id.Value,
            LatinName = job.LatinName,
            LocalName = job.LocalName
        };
    }

    public async Task<JobDto> CreateAsync(JobDto jobDto, CancellationToken cancellationToken = default)
    {
        var job = new Job(
            JobId.Create(),
            jobDto.LatinName,
            jobDto.LocalName);

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync(cancellationToken);

        return new JobDto
        {
            Id = job.Id.Value,
            LatinName = job.LatinName,
            LocalName = job.LocalName
        };
    }

    public async Task<JobDto> UpdateAsync(Guid id, JobDto jobDto, CancellationToken cancellationToken = default)
    {
        var job = await _context.Jobs
            .FirstOrDefaultAsync(j => j.Id.Value == id, cancellationToken);

        if (job == null)
            throw new ArgumentException($"Job with ID {id} not found.");

        // Create new job with updated values
        var updatedJob = new Job(
            job.Id,
            jobDto.LatinName,
            jobDto.LocalName);

        _context.Jobs.Update(updatedJob);
        await _context.SaveChangesAsync(cancellationToken);

        return new JobDto
        {
            Id = updatedJob.Id.Value,
            LatinName = updatedJob.LatinName,
            LocalName = updatedJob.LocalName
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await _context.Jobs
            .FirstOrDefaultAsync(j => j.Id.Value == id, cancellationToken);

        if (job != null)
        {
            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Jobs
            .AnyAsync(j => j.Id.Value == id, cancellationToken);
    }
}

