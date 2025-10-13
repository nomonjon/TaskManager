namespace TaskManager.Infrastructure.Repositories;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;

public class ProjectRepo(
    AppDbContext _context,
    ILogger<ProjectRepo> _logger) : IProjectRepo
{
    private readonly AppDbContext context = _context;
    private readonly ILogger<ProjectRepo> logger = _logger;

    public async Task<Project> AddAsync(Guid userId, Project project, CancellationToken cancellationToken)
    {
        try
        {
            await context.Projects.AddAsync(project, cancellationToken);
            await context.SaveChangesAsync();

            return project;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while adding project {ProjectId}", project.Id);
            throw;
        }
    }

    public async Task<Project> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var project = await context.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (project is null)
            {
                logger.LogWarning("Attempted to delete non-existing project {ProjectId}", id);
                return null!;
            }

            context.Projects.Remove(project);
            await context.SaveChangesAsync();
            return project;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while deleting project {ProjectId}", id);
            throw;
        }
    }

    public async Task<List<Project>> GetAllAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await context.Projects.AsNoTracking().Include(p => p.Tasks).ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while retrieving all projects");
            throw;
        }
    }

    public async Task<Project> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var project = await context.Projects
                .AsNoTracking()
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

            if (project is null)
            {
                logger.LogWarning("Project with id {ProjectId} not found", id);
                return null!;
            }

            return project;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while retrieving project {ProjectId}", id);
            throw;
        }
    }

    public async Task<Project> UpdateAsync(Project project, CancellationToken cancellationToken)
    {
        try
        {
            context.Projects.Update(project);
            await context.SaveChangesAsync(cancellationToken);
            return project;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while updating project {ProjectId}", project.Id);
            throw;
        }
    }
}
