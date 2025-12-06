using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeWebbApi.Repositories;
using EmployeeWebbApi.DTO;
using EmployeeWebbApi.Authorization;
using MesClasses.Models;

namespace EmployeeWebbApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectRepository _repository;
        private readonly ILogger<ProjectsController> _logger;

        public ProjectsController(IProjectRepository repository, ILogger<ProjectsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        [HttpGet]
        [PermissionRequired(Permissions.ViewProjects)]
        public async Task<ActionResult<IEnumerable<ProjectDTO>>> GetAll()
        {
            try
            {
                var projects = await _repository.GetAllAsync();
                var dtos = projects.Select(p => new ProjectDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    ActualEndDate = p.ActualEndDate,
                    Status = p.Status,
                    Budget = p.Budget,
                    ActualCost = p.ActualCost,
                    ProjectManager = p.ProjectManager,
                    Client = p.Client,
                    CompletionPercentage = p.CompletionPercentage,
                    Priority = p.Priority,
                    Category = p.Category,
                    Tags = p.Tags,
                    Deliverables = p.Deliverables,
                    RisksAndIssues = p.RisksAndIssues,
                    PhotoUrl = p.PhotoUrl,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    TeamSize = p.TeamSize,
                    IsOverdue = p.IsOverdue,
                    Employees = p.EmployeeProjects.Select(ep => new EmployeeProjectDTO
                    {
                        Id = ep.Id,
                        EmployeeId = ep.EmployeeId,
                        EmployeeName = ep.Employee?.FullName ?? "",
                        ProjectId = ep.ProjectId,
                        Role = ep.Role,
                        AssignedDate = ep.AssignedDate,
                        RemovedDate = ep.RemovedDate,
                        AllocationPercentage = ep.AllocationPercentage,
                        Responsibilities = ep.Responsibilities,
                        IsActive = ep.IsActive
                    }).ToList()
                });
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving projects");
                return StatusCode(500, new { message = "An error occurred while retrieving projects", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewProjects)]
        public async Task<ActionResult<ProjectDTO>> GetById(int id)
        {
            try
            {
                var project = await _repository.GetByIdAsync(id);
                if (project == null) 
                    return NotFound(new { message = "Project not found", code = "NOT_FOUND" });

                var dto = new ProjectDTO
                {
                    Id = project.Id,
                    Name = project.Name,
                    Description = project.Description,
                    StartDate = project.StartDate,
                    EndDate = project.EndDate,
                    ActualEndDate = project.ActualEndDate,
                    Status = project.Status,
                    Budget = project.Budget,
                    ActualCost = project.ActualCost,
                    ProjectManager = project.ProjectManager,
                    Client = project.Client,
                    CompletionPercentage = project.CompletionPercentage,
                    Priority = project.Priority,
                    Category = project.Category,
                    Tags = project.Tags,
                    Deliverables = project.Deliverables,
                    RisksAndIssues = project.RisksAndIssues,
                    PhotoUrl = project.PhotoUrl,
                    CreatedAt = project.CreatedAt,
                    UpdatedAt = project.UpdatedAt,
                    TeamSize = project.TeamSize,
                    IsOverdue = project.IsOverdue,
                    Employees = project.EmployeeProjects.Select(ep => new EmployeeProjectDTO
                    {
                        Id = ep.Id,
                        EmployeeId = ep.EmployeeId,
                        EmployeeName = ep.Employee?.FullName ?? "",
                        ProjectId = ep.ProjectId,
                        Role = ep.Role,
                        AssignedDate = ep.AssignedDate,
                        RemovedDate = ep.RemovedDate,
                        AllocationPercentage = ep.AllocationPercentage,
                        Responsibilities = ep.Responsibilities,
                        IsActive = ep.IsActive
                    }).ToList()
                };
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving project {ProjectId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the project", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.ManageProjects)]
        public async Task<ActionResult<ProjectDTO>> Create([FromBody] CreateProjectDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });
                }

                var project = new Project
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    ActualEndDate = dto.ActualEndDate,
                    Status = dto.Status,
                    Budget = dto.Budget,
                    ActualCost = dto.ActualCost,
                    ProjectManager = dto.ProjectManager,
                    Client = dto.Client,
                    CompletionPercentage = dto.CompletionPercentage,
                    Priority = dto.Priority,
                    Category = dto.Category,
                    Tags = dto.Tags,
                    Deliverables = dto.Deliverables,
                    RisksAndIssues = dto.RisksAndIssues,
                    PhotoUrl = dto.PhotoUrl
                };

                var created = await _repository.CreateAsync(project);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, new ProjectDTO
                {
                    Id = created.Id,
                    Name = created.Name,
                    Description = created.Description,
                    StartDate = created.StartDate,
                    EndDate = created.EndDate,
                    ActualEndDate = created.ActualEndDate,
                    Status = created.Status,
                    Budget = created.Budget,
                    ActualCost = created.ActualCost,
                    ProjectManager = created.ProjectManager,
                    Client = created.Client,
                    CompletionPercentage = created.CompletionPercentage,
                    Priority = created.Priority,
                    Category = created.Category,
                    Tags = created.Tags,
                    Deliverables = created.Deliverables,
                    RisksAndIssues = created.RisksAndIssues,
                    PhotoUrl = created.PhotoUrl,
                    CreatedAt = created.CreatedAt,
                    UpdatedAt = created.UpdatedAt,
                    TeamSize = created.TeamSize,
                    IsOverdue = created.IsOverdue
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project");
                return StatusCode(500, new { message = "An error occurred while creating the project", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("{id}")]
        [PermissionRequired(Permissions.ManageProjects)]
        public async Task<ActionResult<ProjectDTO>> Update(int id, [FromBody] CreateProjectDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });
                }

                var project = new Project
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    ActualEndDate = dto.ActualEndDate,
                    Status = dto.Status,
                    Budget = dto.Budget,
                    ActualCost = dto.ActualCost,
                    ProjectManager = dto.ProjectManager,
                    Client = dto.Client,
                    CompletionPercentage = dto.CompletionPercentage,
                    Priority = dto.Priority,
                    Category = dto.Category,
                    Tags = dto.Tags,
                    Deliverables = dto.Deliverables,
                    RisksAndIssues = dto.RisksAndIssues,
                    PhotoUrl = dto.PhotoUrl
                };

                var updated = await _repository.UpdateAsync(id, project);
                if (updated == null) 
                    return NotFound(new { message = "Project not found", code = "NOT_FOUND" });

                return Ok(new ProjectDTO
                {
                    Id = updated.Id,
                    Name = updated.Name,
                    Description = updated.Description,
                    StartDate = updated.StartDate,
                    EndDate = updated.EndDate,
                    ActualEndDate = updated.ActualEndDate,
                    Status = updated.Status,
                    Budget = updated.Budget,
                    ActualCost = updated.ActualCost,
                    ProjectManager = updated.ProjectManager,
                    Client = updated.Client,
                    CompletionPercentage = updated.CompletionPercentage,
                    Priority = updated.Priority,
                    Category = updated.Category,
                    Tags = updated.Tags,
                    Deliverables = updated.Deliverables,
                    RisksAndIssues = updated.RisksAndIssues,
                    PhotoUrl = updated.PhotoUrl,
                    CreatedAt = updated.CreatedAt,
                    UpdatedAt = updated.UpdatedAt,
                    TeamSize = updated.TeamSize,
                    IsOverdue = updated.IsOverdue
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project {ProjectId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the project", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost("{id}/assign")]
        [PermissionRequired(Permissions.ManageProjects)]
        public async Task<ActionResult> AssignEmployee(int id, [FromBody] AssignEmployeeDTO dto)
        {
            try
            {
                var result = await _repository.AssignEmployeeAsync(id, dto.EmployeeId, dto.Role, dto.AllocationPercentage, dto.Responsibilities);
                if (!result) 
                    return BadRequest(new { message = "Employee already assigned or project not found", code = "ASSIGNMENT_FAILED" });
                return Ok(new { message = "Employee assigned successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning employee to project {ProjectId}", id);
                return StatusCode(500, new { message = "An error occurred while assigning the employee", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id}/assign/{employeeId}")]
        [PermissionRequired(Permissions.ManageProjects)]
        public async Task<ActionResult> RemoveEmployee(int id, int employeeId)
        {
            try
            {
                var result = await _repository.RemoveEmployeeAsync(id, employeeId);
                if (!result) 
                    return NotFound(new { message = "Assignment not found", code = "NOT_FOUND" });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing employee from project {ProjectId}", id);
                return StatusCode(500, new { message = "An error occurred while removing the employee", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManageProjects)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result) 
                    return NotFound(new { message = "Project not found", code = "NOT_FOUND" });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project {ProjectId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the project", code = "INTERNAL_ERROR" });
            }
        }
    }
}
