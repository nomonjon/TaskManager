using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Mappers;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public class ProjectService(
    IProjectRepo _projectRepo,
    IUserRepo _userRepo,
    IAppLogger<ProjectService> _logger)
{
    private readonly IProjectRepo projectRepo = _projectRepo;
    private readonly IUserRepo userRepo = _userRepo;
    private readonly IAppLogger<ProjectService> logger = _logger;

    public async Task<List<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving all projects");
        try
        {
            var projects = await projectRepo.GetAllAsync(cancellationToken);
            return projects.Select(p => p.ToProjectDto()).ToList();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Retrieving all projects was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving projects");
            throw new ProjectServiceException("Failed to retrieve projects. Please try again later.", ex);
        }

    }

    public async Task<ProjectDto> GetProjectAsync(Guid id, CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving project with id {id}", id);
        try
        {
            var project = await projectRepo.GetByIdAsync(id, cancellationToken);
            if (project is null)
            {
                logger.LogWarning("Project with id {id} not found", id);
                throw new NotFoundException("Project", id);
            }

            return project.ToProjectDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Retrieving project with id {id} was cancelled", id);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving project with id {id}", id);
            throw new ProjectServiceException("Failed to retrieve project. Please try again later.", ex);
        }

    }

    public async Task<ProjectDto> CreateProjectAsync(Guid userId, CreateProjectDto project, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating new project");
        try
        {
            if (await userRepo.GetByIdAsync(userId, cancellationToken) is null)
            {
                throw new NotFoundException("User", userId);
            }
            if (project is null)
            {
                logger.LogWarning("Project is null");
                throw new ArgumentNullException(nameof(project), "Project can not be null.");
            }

            var newProject = await projectRepo.AddAsync(userId, project.ToProject(userId), cancellationToken);

            return newProject.ToProjectDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Creating project was cancelled");
            throw;
        }
        catch (ArgumentNullException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while creating project");
            throw new ProjectServiceException("Failed to create project. Please try again later.", ex);
        }
    }

    public async Task<ProjectDto> UpdateProjectAsync(Guid id, UpdateProjectDto projectDto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating project with id {id}", id);
        try
        {
            var project = await projectRepo.GetByIdAsync(id, cancellationToken);
            if (project is null)
            {
                logger.LogWarning("Project with id {id} not found", id);
                throw new NotFoundException("Project", id);
            }
            project.ToProject(projectDto);
            var updatedProject = await projectRepo.UpdateAsync(project, cancellationToken);

            return updatedProject.ToProjectDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Updating project with id {id} was cancelled", id);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while updating project with id {id}", id);
            throw new ProjectServiceException("Failed to update project. Please try again later.", ex);
        }
    }

    public async Task<ProjectDto> DeleteProjectAsync(Guid id, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting project with id {id}", id);
        try
        {
            var project = await projectRepo.DeleteAsync(id, cancellationToken);
            if (project is null)
            {
                logger.LogWarning("Project with id {id} not found", id);
                throw new NotFoundException("Project", id);
            }

            return project.ToProjectDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Deleting project with id {id} was cancelled", id);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while deleting project with id {id}", id);
            throw new ProjectServiceException("Failed to delete project. Please try again later.", ex);
        }
    }
}
