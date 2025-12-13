using EmployeeWebbApi.Repositories;
using EmployeeWebbApi.Authorization;
using MesClasses.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace EmployeeWebbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : BaseApiController
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly EmployeeWebbApi.Services.IExportService _exportService;
        private readonly EmployeeWebbApi.Services.IFileStorageService _fileStorageService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(
            IEmployeeRepository employeeRepository,
            EmployeeWebbApi.Services.IExportService exportService,
            EmployeeWebbApi.Services.IFileStorageService fileStorageService,
            IWebHostEnvironment environment,
            ILogger<EmployeeController> logger)
        {
            _employeeRepository = employeeRepository;
            _exportService = exportService;
            _fileStorageService = fileStorageService;
            _environment = environment;
            _logger = logger;
        }

        /// <summary>
        /// Override base method to provide employee ID resolution
        /// </summary>
        protected new async Task<int?> GetCurrentEmployeeIdAsync()
        {
            // Try base implementation first (checks claims)
            var baseResult = await base.GetCurrentEmployeeIdAsync();
            if (baseResult.HasValue) return baseResult;

            // Fallback: lookup by username
            if (string.IsNullOrEmpty(CurrentUsername)) return null;
            
            var employee = await _employeeRepository.GetEmployeeByUsername(CurrentUsername);
            return employee?.EmployeeId;
        }

        [HttpGet]
        [PermissionRequired(Permissions.ViewAllEmployees, Permissions.ViewOwnEmployee)]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                var employees = await _employeeRepository.GetEmployees();
                
                // DATA-LEVEL FILTERING: Apply based on permissions and roles
                if (HasRole(Roles.Admin))
                {
                    // Admin: see all employees
                    return Ok(employees);
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: see only employees from their department
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return Ok(new List<Employee>()); // No employee record found
                    }
                    
                    var managerEmployee = await _employeeRepository.GetEmployee(currentEmployeeId.Value);
                    if (managerEmployee == null)
                    {
                        return Ok(new List<Employee>()); // Manager employee record not found
                    }
                    
                    // Filter employees by manager's department
                    var filteredEmployees = employees.Where(e => e.DepartmentId == managerEmployee.DepartmentId);
                    return Ok(filteredEmployees);
                }
                else if (HasPermission(Permissions.ViewOwnEmployee))
                {
                    // Employee: see only themselves
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return Ok(new List<Employee>()); // No employee record found
                    }
                    
                    var filteredEmployees = employees.Where(e => e.EmployeeId == currentEmployeeId.Value);
                    return Ok(filteredEmployees);
                }
                
                // No permission at all
                return ForbiddenResponse("You do not have permission to view employees");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employees");
                return StatusCode(500, "Error retrieving data from the database");
            }
        }

        [HttpGet("{id:int}")]
        [PermissionRequired(Permissions.ViewAllEmployees, Permissions.ViewOwnEmployee)]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            try
            {
                var result = await _employeeRepository.GetEmployee(id);
                if (result == null) return NotFound();
                
                // Data-level filtering: Apply based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can view any employee
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only view employees from their department
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return StatusCode(403, new { message = "Employee record not found", code = "NO_EMPLOYEE_RECORD" });
                    }
                    
                    var managerEmployee = await _employeeRepository.GetEmployee(currentEmployeeId.Value);
                    if (managerEmployee == null)
                    {
                        return StatusCode(403, new { message = "Manager employee record not found", code = "NO_EMPLOYEE_RECORD" });
                    }
                    
                    if (result.DepartmentId != managerEmployee.DepartmentId)
                    {
                        return StatusCode(403, new { message = "You can only view employees from your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllEmployees))
                {
                    // Employee: can only view their own data
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || currentEmployeeId.Value != id)
                    {
                        return StatusCode(403, new { message = "You can only view your own employee record", code = "ACCESS_DENIED" });
                    }
                }
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employee {EmployeeId}", id);
                return StatusCode(500, "Error retrieving data from the database");
            }
        }

        [HttpGet("by-username/{username}")]
        [PermissionRequired(Permissions.ViewOwnEmployee)]
        public async Task<ActionResult<Employee>> GetEmployeeByUsername(string username)
        {
            try
            {
                var result = await _employeeRepository.GetEmployeeByUsername(username);
                if (result == null) return NotFound();
                
                // Users can only query their own username
                if (User.Identity?.Name != username && !HasPermission(Permissions.ViewAllEmployees))
                {
                    return Forbid();
                }
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employee by username {Username}", username);
                return StatusCode(500, "Error retrieving data from the database");
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.CreateEmployees)]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] Employee employee)
        {
            try
            {
                if (employee == null) 
                    return BadRequest(new { message = "Employee data is required." });

                // Validate required fields
                if (string.IsNullOrWhiteSpace(employee.FirstName))
                    ModelState.AddModelError("firstName", "First name is required.");
                else if (employee.FirstName.Length < 2)
                    ModelState.AddModelError("firstName", "First name must be at least 2 characters long.");
                
                if (string.IsNullOrWhiteSpace(employee.LastName))
                    ModelState.AddModelError("lastName", "Last name is required.");
                else if (employee.LastName.Length < 2)
                    ModelState.AddModelError("lastName", "Last name must be at least 2 characters long.");
                
                if (string.IsNullOrWhiteSpace(employee.Email))
                    ModelState.AddModelError("email", "Email is required.");
                
                // Gender and Address are optional for now
                // if (string.IsNullOrWhiteSpace(employee.Gender))
                //     ModelState.AddModelError("gender", "Gender is required.");
                
                // if (string.IsNullOrWhiteSpace(employee.Address))
                //     ModelState.AddModelError("address", "Address is required.");
                
                if (employee.DepartmentId <= 0)
                    ModelState.AddModelError("departmentId", "Department is required.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existing = await _employeeRepository.GetEmployeeByEmail(employee.Email);
                if (existing != null)
                {
                    ModelState.AddModelError("email", "Employee email already in use");
                    return BadRequest(ModelState);
                }

                // Set HireDate if not provided
                if (employee.HireDate == default(DateTime))
                    employee.HireDate = DateTime.Now;

                var created = await _employeeRepository.AddEmployee(employee);
                return CreatedAtAction(nameof(GetEmployee), new { id = created.EmployeeId }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating employee");
                return StatusCode(500, new { message = "An error occurred while creating the employee", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("{id:int}")]
        [PermissionRequired(Permissions.EditEmployees)]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            try
            {
                if (employee == null)
                    return BadRequest("Employee data is required.");
                if (employee.EmployeeId != id)
                    return BadRequest("EmployeeId in body must match id in URL.");
                if (string.IsNullOrWhiteSpace(employee.Email))
                    ModelState.AddModelError("email", "Email is required.");
                if (string.IsNullOrWhiteSpace(employee.FirstName))
                    ModelState.AddModelError("firstName", "First name is required.");
                if (string.IsNullOrWhiteSpace(employee.LastName))
                    ModelState.AddModelError("lastName", "Last name is required.");
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var updated = await _employeeRepository.UpdateEmployee(employee);
                if (updated == null)
                    return NotFound(new { message = "Employee not found." });

                return Ok(new { message = $"Employee with id {id} updated successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee {EmployeeId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the employee", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost("{id:int}/photo")]
        [RequestSizeLimit(5 * 1024 * 1024)] // 5MB limit
        [PermissionRequired(Permissions.EditEmployees)]
        public async Task<ActionResult> UploadPhoto(int id, [FromForm] IFormFile photo)
        {
            try
            {
                if (photo == null || photo.Length == 0)
                    return BadRequest(new { message = "No photo uploaded" });

                // Validate file type
                var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png" };
                if (!allowedTypes.Contains(photo.ContentType.ToLower()))
                    return BadRequest(new { message = "Only JPG and PNG images are allowed" });

                // Validate file size (5MB)
                if (photo.Length > 5 * 1024 * 1024)
                    return BadRequest(new { message = "File size exceeds 5MB limit" });

                // Check if employee exists
                var employee = await _employeeRepository.GetEmployee(id);
                if (employee == null)
                    return NotFound(new { message = "Employee not found" });

                // Delete old photo if exists
                if (!string.IsNullOrEmpty(employee.PhotoUrl))
                {
                    await _fileStorageService.DeleteFileAsync(employee.PhotoUrl);
                }

                // Save new photo using FileStorageService
                using (var stream = photo.OpenReadStream())
                {
                    var photoPath = await _fileStorageService.SaveEmployeePhotoAsync(id, stream, photo.FileName);
                    
                    // Update employee photo URL
                    employee.PhotoUrl = photoPath;
                    await _employeeRepository.UpdateEmployee(employee);
                    
                    return Ok(new { photoUrl = employee.PhotoUrl });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading photo for employee {EmployeeId}", id);
                return StatusCode(500, new { message = "An error occurred while uploading the photo", code = "UPLOAD_ERROR" });
            }
        }

        [HttpDelete("{id:int}")]
        [PermissionRequired(Permissions.DeleteEmployees)]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var deleted = await _employeeRepository.DeleteEmployee(id);
                if (!deleted)
                    return NotFound(new { message = $"Employee with id {id} not found." });
                return Ok(new { message = $"Employee with id {id} deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee {EmployeeId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the employee", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("search/{name?}")]
        [PermissionRequired(Permissions.ViewAllEmployees, Permissions.ViewOwnEmployee)]
        public async Task<IActionResult> Search(string name = "")
        {
            try
            {
                var results = await _employeeRepository.Search(name);
                return Ok(results);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error searching employees");
            }
        }

        [HttpPost("{id:int}/assign-position")]
        [PermissionRequired(Permissions.ManagePositions)]
        public async Task<IActionResult> AssignToPosition(int id, [FromBody] AssignPositionRequest request)
        {
            try
            {
                var employee = await _employeeRepository.GetEmployee(id);
                if (employee == null)
                    return NotFound(new { message = "Employee not found", code = "NOT_FOUND" });

                employee.PositionId = request.PositionId;
                var updated = await _employeeRepository.UpdateEmployee(employee);
                
                if (updated != null)
                {
                    _logger.LogInformation("Employee {EmployeeId} assigned to position {PositionId}", id, request.PositionId);
                    return Ok(new { message = "Employee assigned to position successfully" });
                }
                
                return StatusCode(500, new { message = "Failed to assign position", code = "UPDATE_FAILED" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning employee {EmployeeId} to position", id);
                return StatusCode(500, new { message = "An error occurred while assigning position", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id:int}/remove-position")]
        [PermissionRequired(Permissions.ManagePositions)]
        public async Task<IActionResult> RemoveFromPosition(int id)
        {
            try
            {
                var employee = await _employeeRepository.GetEmployee(id);
                if (employee == null)
                    return NotFound(new { message = "Employee not found", code = "NOT_FOUND" });

                employee.PositionId = null;
                var updated = await _employeeRepository.UpdateEmployee(employee);
                
                if (updated != null)
                {
                    _logger.LogInformation("Employee {EmployeeId} removed from position", id);
                    return Ok(new { message = "Employee removed from position successfully" });
                }
                
                return StatusCode(500, new { message = "Failed to remove position", code = "UPDATE_FAILED" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing employee {EmployeeId} from position", id);
                return StatusCode(500, new { message = "An error occurred while removing position", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost("bulk/delete")]
        [PermissionRequired(Permissions.DeleteEmployees)]
        [RoleRequired(Roles.Admin, Roles.Manager)]
        public async Task<IActionResult> BulkDelete([FromBody] BulkDeleteRequest request)
        {
            try
            {
                if (request?.Ids == null || !request.Ids.Any())
                    return BadRequest(new { message = "Employee IDs are required." });

                var deletedCount = 0;
                var errors = new List<string>();

                foreach (var id in request.Ids)
                {
                    try
                    {
                        var deleted = await _employeeRepository.DeleteEmployee(id);
                        if (deleted) deletedCount++;
                        else errors.Add($"Employee {id} not found");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error deleting employee {EmployeeId} during bulk delete", id);
                        errors.Add($"Error deleting employee {id}");
                    }
                }

                return Ok(new
                {
                    message = $"Successfully deleted {deletedCount} of {request.Ids.Count} employees.",
                    deletedCount,
                    totalRequested = request.Ids.Count,
                    errors = errors.Any() ? errors : null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing bulk delete");
                return StatusCode(500, new { message = "An error occurred during bulk delete operation", code = "BULK_DELETE_ERROR" });
            }
        }

        [HttpPost("bulk/export")]
        [PermissionRequired(Permissions.ExportData)]
        public async Task<IActionResult> BulkExport([FromBody] BulkExportRequest request)
        {
            try
            {
                if (request?.Ids == null || !request.Ids.Any())
                    return BadRequest(new { message = "Employee IDs are required." });

                var employees = new List<Employee>();
                foreach (var id in request.Ids)
                {
                    var employee = await _employeeRepository.GetEmployee(id);
                    if (employee != null)
                        employees.Add(employee);
                }

                return Ok(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting employees");
                return StatusCode(500, new { message = "An error occurred while exporting data", code = "EXPORT_ERROR" });
            }
        }

        [HttpGet("export/pdf")]
        [PermissionRequired(Permissions.ExportData)]
        public async Task<IActionResult> ExportToPdf([FromQuery] List<int>? ids = null)
        {
            try
            {
                var employees = await _employeeRepository.GetEmployees();
                var employeeList = employees.ToList();
                
                if (ids != null && ids.Any())
                {
                    employeeList = employeeList.Where(e => ids.Contains(e.EmployeeId)).ToList();
                }

                var pdfBytes = _exportService.GenerateEmployeeListPdf(employeeList);
                
                return File(pdfBytes, "application/pdf", $"Employees_{DateTime.Now:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error generating PDF: {ex.Message}" });
            }
        }

        [HttpGet("export/excel")]
        [PermissionRequired(Permissions.ExportData)]
        public async Task<IActionResult> ExportToExcel([FromQuery] List<int>? ids = null)
        {
            try
            {
                var employees = await _employeeRepository.GetEmployees();
                var employeeList = employees.ToList();
                
                if (ids != null && ids.Any())
                {
                    employeeList = employeeList.Where(e => ids.Contains(e.EmployeeId)).ToList();
                }

                var excelBytes = _exportService.GenerateEmployeeListExcel(employeeList);
                
                return File(excelBytes, 
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                    $"Employees_{DateTime.Now:yyyyMMdd}.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating Excel export");
                return StatusCode(500, new { message = "An error occurred while generating Excel file", code = "EXCEL_GENERATION_ERROR" });
            }
        }

        [HttpGet("{id:int}/export/pdf")]
        [PermissionRequired(Permissions.ExportData)]
        public async Task<IActionResult> ExportEmployeeDetailToPdf(int id)
        {
            try
            {
                var employee = await _employeeRepository.GetEmployee(id);
                if (employee == null)
                    return NotFound(new { message = "Employee not found" });

                var pdfBytes = _exportService.GenerateEmployeeDetailPdf(employee);
                
                return File(pdfBytes, "application/pdf", $"Employee_{employee.FirstName}_{employee.LastName}_{DateTime.Now:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating employee detail PDF for employee {EmployeeId}", id);
                return StatusCode(500, new { message = "An error occurred while generating PDF", code = "PDF_GENERATION_ERROR" });
            }
        }
    }

    public class BulkDeleteRequest
    {
        public List<int> Ids { get; set; } = new();
    }

    public class BulkExportRequest
    {
        public List<int> Ids { get; set; } = new();
    }

    public class AssignPositionRequest
    {
        public int PositionId { get; set; }
    }
}
