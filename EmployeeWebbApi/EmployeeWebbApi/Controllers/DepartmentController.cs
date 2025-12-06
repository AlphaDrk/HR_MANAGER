using Microsoft.AspNetCore.Mvc;
using MesClasses.Models;
using EmployeeWebbApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using EmployeeWebbApi.Authorization;

namespace EmployeeWebbApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly ILogger<DepartmentController> _logger;

        public DepartmentController(
            IDepartmentRepository departmentRepository,
            ILogger<DepartmentController> logger)
        {
            _departmentRepository = departmentRepository;
            _logger = logger;
        }

        // GET: api/Department
        [HttpGet]
        [PermissionRequired(Permissions.ViewDepartments)]
        public async Task<IActionResult> GetAllDepartments()
        {
            try
            {
                var departments = await _departmentRepository.GetAllDepartmentsAsync();
                return Ok(departments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving departments");
                return StatusCode(500, new { message = "An error occurred while retrieving departments", code = "INTERNAL_ERROR" });
            }
        }

        // GET: api/Department/5
        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewDepartments)]
        public async Task<IActionResult> GetDepartment(int id)
        {
            try
            {
                var department = await _departmentRepository.GetDepartmentByIdAsync(id);
                if (department == null)
                    return NotFound(new { message = "Department not found", code = "NOT_FOUND" });
                return Ok(department);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving department {DepartmentId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the department", code = "INTERNAL_ERROR" });
            }
        }

        // POST: api/Department
        [HttpPost]
        [PermissionRequired(Permissions.ManageDepartments)]
        public async Task<IActionResult> CreateDepartment(Department department)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });
                }

                var existing = await _departmentRepository.GetAllDepartmentsAsync();
                if (existing.Any(d => d.DepartmentName == department.DepartmentName))
                {
                    return Conflict(new { message = "A department with this name already exists", code = "DUPLICATE_NAME" });
                }

                var created = await _departmentRepository.CreateDepartmentAsync(department);
                return CreatedAtAction(nameof(GetDepartment),
                    new { id = created.DepartmentId }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating department");
                return StatusCode(500, new { message = "An error occurred while creating the department", code = "INTERNAL_ERROR" });
            }
        }

        // PUT: api/Department/5
        [HttpPut("{id}")]
        [PermissionRequired(Permissions.ManageDepartments)]
        public async Task<IActionResult> UpdateDepartment(int id, Department department)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });
                }

                var existing = await _departmentRepository.GetAllDepartmentsAsync();
                if (existing.Any(d => d.DepartmentName == department.DepartmentName && d.DepartmentId != id))
                {
                    return Conflict(new { message = "Another department with this name already exists", code = "DUPLICATE_NAME" });
                }

                var updated = await _departmentRepository.UpdateDepartmentAsync(id, department);
                if (updated == null)
                    return NotFound(new { message = "Department not found", code = "NOT_FOUND" });

                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating department {DepartmentId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the department", code = "INTERNAL_ERROR" });
            }
        }

        // DELETE: api/Department/5
        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManageDepartments)]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                var deleted = await _departmentRepository.DeleteDepartmentAsync(id);
                if (!deleted)
                    return NotFound(new { message = "Department not found", code = "NOT_FOUND" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting department {DepartmentId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the department", code = "INTERNAL_ERROR" });
            }
        }
    }
}
