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
    public class PositionsController : ControllerBase
    {
        private readonly IPositionRepository _repository;
        private readonly ILogger<PositionsController> _logger;

        public PositionsController(IPositionRepository repository, ILogger<PositionsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        [HttpGet]
        [PermissionRequired(Permissions.ViewPositions)]
        public async Task<ActionResult<IEnumerable<PositionDTO>>> GetAll()
        {
            try
            {
                var positions = await _repository.GetAllAsync();
                var dtos = positions.Select(p => new PositionDTO
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    BaseSalary = p.BaseSalary,
                    MaxSalary = p.MaxSalary,
                    Level = p.Level,
                    Department = p.Department,
                    Status = p.Status,
                    OpenPositions = p.OpenPositions,
                    RequiredSkills = p.RequiredSkills,
                    Responsibilities = p.Responsibilities,
                    YearsOfExperience = p.YearsOfExperience,
                    EmployeeCount = p.Employees?.Count ?? 0,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                });
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving positions");
                return StatusCode(500, new { message = "An error occurred while retrieving positions", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewPositions)]
        public async Task<ActionResult<PositionDTO>> GetById(int id)
        {
            try
            {
                var position = await _repository.GetByIdAsync(id);
                if (position == null) 
                    return NotFound(new { message = "Position not found", code = "NOT_FOUND" });

                return Ok(new PositionDTO
                {
                    Id = position.Id,
                    Title = position.Title,
                    Description = position.Description,
                    BaseSalary = position.BaseSalary,
                    MaxSalary = position.MaxSalary,
                    Level = position.Level,
                    Department = position.Department,
                    Status = position.Status,
                    OpenPositions = position.OpenPositions,
                    RequiredSkills = position.RequiredSkills,
                    Responsibilities = position.Responsibilities,
                    YearsOfExperience = position.YearsOfExperience,
                    EmployeeCount = position.Employees?.Count ?? 0,
                    CreatedAt = position.CreatedAt,
                    UpdatedAt = position.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving position {PositionId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the position", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.ManagePositions)]
        public async Task<ActionResult<PositionDTO>> Create([FromBody] CreatePositionDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });
                }

                var position = new Position
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    BaseSalary = dto.BaseSalary,
                    MaxSalary = dto.MaxSalary,
                    Level = dto.Level,
                    Department = dto.Department,
                    Status = dto.Status,
                    OpenPositions = dto.OpenPositions,
                    RequiredSkills = dto.RequiredSkills,
                    Responsibilities = dto.Responsibilities,
                    YearsOfExperience = dto.YearsOfExperience
                };

                var created = await _repository.CreateAsync(position);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, new PositionDTO
                {
                    Id = created.Id,
                    Title = created.Title,
                    Description = created.Description,
                    BaseSalary = created.BaseSalary,
                    MaxSalary = created.MaxSalary,
                    Level = created.Level,
                    Department = created.Department,
                    Status = created.Status,
                    OpenPositions = created.OpenPositions,
                    RequiredSkills = created.RequiredSkills,
                    Responsibilities = created.Responsibilities,
                    YearsOfExperience = created.YearsOfExperience,
                    EmployeeCount = 0,
                    CreatedAt = created.CreatedAt,
                    UpdatedAt = created.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating position");
                return StatusCode(500, new { message = "An error occurred while creating the position", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("{id}")]
        [PermissionRequired(Permissions.ManagePositions)]
        public async Task<ActionResult<PositionDTO>> Update(int id, [FromBody] CreatePositionDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });
                }

                var position = new Position
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    BaseSalary = dto.BaseSalary,
                    MaxSalary = dto.MaxSalary,
                    Level = dto.Level,
                    Department = dto.Department,
                    Status = dto.Status,
                    OpenPositions = dto.OpenPositions,
                    RequiredSkills = dto.RequiredSkills,
                    Responsibilities = dto.Responsibilities,
                    YearsOfExperience = dto.YearsOfExperience
                };

                var updated = await _repository.UpdateAsync(id, position);
                if (updated == null) 
                    return NotFound(new { message = "Position not found", code = "NOT_FOUND" });

                return Ok(new PositionDTO
                {
                    Id = updated.Id,
                    Title = updated.Title,
                    Description = updated.Description,
                    BaseSalary = updated.BaseSalary,
                    MaxSalary = updated.MaxSalary,
                    Level = updated.Level,
                    Department = updated.Department,
                    Status = updated.Status,
                    OpenPositions = updated.OpenPositions,
                    RequiredSkills = updated.RequiredSkills,
                    Responsibilities = updated.Responsibilities,
                    YearsOfExperience = updated.YearsOfExperience,
                    EmployeeCount = updated.Employees?.Count ?? 0,
                    CreatedAt = updated.CreatedAt,
                    UpdatedAt = updated.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating position {PositionId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the position", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManagePositions)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result) 
                    return NotFound(new { message = "Position not found", code = "NOT_FOUND" });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting position {PositionId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the position", code = "INTERNAL_ERROR" });
            }
        }
    }
}
