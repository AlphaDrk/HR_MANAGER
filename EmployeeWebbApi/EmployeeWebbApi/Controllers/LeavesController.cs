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
    public class LeavesController : BaseApiController
    {
        private readonly ILeaveRepository _repository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ILogger<LeavesController> _logger;

        public LeavesController(ILeaveRepository repository, IEmployeeRepository employeeRepository, ILogger<LeavesController> logger)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
            _logger = logger;
        }

        /// <summary>
        /// Override to provide employee ID resolution with repository access
        /// </summary>
        protected new async Task<int?> GetCurrentEmployeeIdAsync()
        {
            var baseResult = await base.GetCurrentEmployeeIdAsync();
            if (baseResult.HasValue) return baseResult;

            if (string.IsNullOrEmpty(CurrentUsername)) return null;
            var employee = await _employeeRepository.GetEmployeeByUsername(CurrentUsername);
            return employee?.EmployeeId;
        }

        [HttpGet]
        [PermissionRequired(Permissions.ViewAllLeaves, Permissions.ViewOwnLeaves)]
        public async Task<ActionResult<IEnumerable<LeaveDTO>>> GetAll()
        {
            var leaves = await _repository.GetAllAsync();
            
            // DATA-LEVEL FILTERING: Apply based on permissions and roles
            if (HasRole(Roles.Admin))
            {
                // Admin: see all leaves
            }
            else if (HasRole(Roles.Manager))
            {
                // Manager: see only leaves from employees in their department
                var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                if (!currentEmployeeId.HasValue)
                {
                    return Ok(new List<LeaveDTO>()); // No employee record found
                }
                
                var managerEmployee = await _employeeRepository.GetEmployee(currentEmployeeId.Value);
                if (managerEmployee == null)
                {
                    return Ok(new List<LeaveDTO>()); // Manager employee record not found
                }
                
                // Filter leaves by manager's department
                leaves = leaves.Where(l => l.Employee?.DepartmentId == managerEmployee.DepartmentId);
            }
            else if (HasPermission(Permissions.ViewOwnLeaves))
            {
                // Employee: see only their own leaves
                var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                if (!currentEmployeeId.HasValue)
                {
                    return Ok(new List<LeaveDTO>()); // No employee record found
                }
                
                leaves = leaves.Where(l => l.EmployeeId == currentEmployeeId.Value);
            }
            else
            {
                return StatusCode(403, new { message = "You do not have permission to view leaves", code = "ACCESS_DENIED" });
            }
            
            var leaveDtos = leaves.Select(l => new LeaveDTO
            {
                LeaveId = l.LeaveId,
                EmployeeId = l.EmployeeId,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                LeaveType = l.LeaveType,
                Status = l.Status,
                Reason = l.Reason,
                Comments = l.Comments,
                RequestDate = l.RequestDate,
                ApprovalDate = l.ApprovalDate,
                ApprovedBy = l.ApprovedBy,
                EmployeeName = l.Employee?.FullName
            });

            return Ok(leaveDtos);
        }

        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewAllLeaves, Permissions.ViewOwnLeaves)]
        public async Task<ActionResult<LeaveDTO>> GetById(int id)
        {
            var leave = await _repository.GetByIdAsync(id);
            if (leave == null)
                return NotFound();

            // DATA-LEVEL FILTERING: Check access based on role
            if (HasRole(Roles.Admin))
            {
                // Admin: can view any leave
            }
            else if (HasRole(Roles.Manager))
            {
                // Manager: can only view leaves from employees in their department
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
                
                if (leave.Employee?.DepartmentId != managerEmployee.DepartmentId)
                {
                    return StatusCode(403, new { message = "You can only view leaves from employees in your department", code = "ACCESS_DENIED" });
                }
            }
            else if (!HasPermission(Permissions.ViewAllLeaves))
            {
                // Employee: can only view their own leaves
                var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                if (!currentEmployeeId.HasValue || leave.EmployeeId != currentEmployeeId.Value)
                {
                    return StatusCode(403, new { message = "You can only view your own leaves", code = "ACCESS_DENIED" });
                }
            }

            var leaveDto = new LeaveDTO
            {
                LeaveId = leave.LeaveId,
                EmployeeId = leave.EmployeeId,
                StartDate = leave.StartDate,
                EndDate = leave.EndDate,
                LeaveType = leave.LeaveType,
                Status = leave.Status,
                Reason = leave.Reason,
                Comments = leave.Comments,
                RequestDate = leave.RequestDate,
                ApprovalDate = leave.ApprovalDate,
                ApprovedBy = leave.ApprovedBy,
                EmployeeName = leave.Employee?.FullName
            };

            return Ok(leaveDto);
        }

        [HttpGet("employee/{employeeId}")]
        [PermissionRequired(Permissions.ViewAllLeaves, Permissions.ViewOwnLeaves)]
        public async Task<ActionResult<IEnumerable<LeaveDTO>>> GetByEmployeeId(int employeeId)
        {
            try
            {
                // SECURITY: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can view any employee's leaves
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only view leaves from employees in their department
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
                    
                    var targetEmployee = await _employeeRepository.GetEmployee(employeeId);
                    if (targetEmployee == null || targetEmployee.DepartmentId != managerEmployee.DepartmentId)
                    {
                        return StatusCode(403, new { message = "You can only view leaves from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllLeaves))
                {
                    // Employee: can only view their own leaves
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || employeeId != currentEmployeeId.Value)
                    {
                        return StatusCode(403, new { message = "You can only view your own leaves", code = "ACCESS_DENIED" });
                    }
                }

                var leaves = await _repository.GetByEmployeeIdAsync(employeeId);
                var leaveDtos = leaves.Select(l => new LeaveDTO
                {
                    LeaveId = l.LeaveId,
                    EmployeeId = l.EmployeeId,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    LeaveType = l.LeaveType,
                    Status = l.Status,
                    Reason = l.Reason,
                    Comments = l.Comments,
                    RequestDate = l.RequestDate,
                    ApprovalDate = l.ApprovalDate,
                    ApprovedBy = l.ApprovedBy,
                    EmployeeName = l.Employee?.FullName
                });

                return Ok(leaveDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving leaves for employee {EmployeeId}", employeeId);
                return StatusCode(500, new { message = "An error occurred while retrieving leaves", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.ManageLeaves, Permissions.CreateOwnLeave)]
        public async Task<ActionResult<LeaveDTO>> Create([FromBody] Leave leave)
        {
            if (leave == null)
                return BadRequest(new { message = "Leave data is required." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // SECURITY: Prevent ID spoofing - employees can only create leaves for themselves
            if (!HasPermission(Permissions.ManageLeaves)) // Only admin/managers have ManageLeaves
            {
                var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                if (!currentEmployeeId.HasValue)
                {
                    return StatusCode(403, new { message = "Employee record not found", code = "NO_EMPLOYEE_RECORD" });
                }
                
                if (leave.EmployeeId != currentEmployeeId.Value)
                {
                    return StatusCode(403, new { message = "You can only create leave requests for yourself", code = "ID_SPOOFING_ATTEMPT" });
                }
            }

            // Set RequestDate if not provided
            if (leave.RequestDate == default(DateTime))
                leave.RequestDate = DateTime.Now;

            // Set Status if not provided
            if (string.IsNullOrWhiteSpace(leave.Status))
                leave.Status = "Pending";

            var createdLeave = await _repository.CreateAsync(leave);
            
            return CreatedAtAction(nameof(GetById), new { id = createdLeave.LeaveId }, 
                new LeaveDTO
                {
                    LeaveId = createdLeave.LeaveId,
                    EmployeeId = createdLeave.EmployeeId,
                    StartDate = createdLeave.StartDate,
                    EndDate = createdLeave.EndDate,
                    LeaveType = createdLeave.LeaveType,
                    Status = createdLeave.Status,
                    Reason = createdLeave.Reason,
                    RequestDate = createdLeave.RequestDate
                });
        }

        [HttpPut("{id}")]
        [PermissionRequired(Permissions.ManageLeaves)]
        public async Task<ActionResult<LeaveDTO>> Update(int id, [FromBody] Leave leave)
        {
            if (leave == null)
                return BadRequest(new { message = "Leave data is required." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != leave.LeaveId)
                return BadRequest(new { message = "ID mismatch." });

            // Fetch existing leave to check ownership
            var existingLeave = await _repository.GetByIdAsync(id);
            if (existingLeave == null)
                return NotFound();

            // SECURITY: Prevent ID spoofing - non-admin users can only update their own leaves
            if (!HasPermission(Permissions.ViewAllLeaves))
            {
                var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                if (!currentEmployeeId.HasValue)
                {
                    return StatusCode(403, new { message = "Employee record not found", code = "NO_EMPLOYEE_RECORD" });
                }
                
                // Check both existing and new employeeId to prevent changing ownership
                if (existingLeave.EmployeeId != currentEmployeeId.Value || leave.EmployeeId != currentEmployeeId.Value)
                {
                    return StatusCode(403, new { message = "You can only update your own leave requests", code = "ID_SPOOFING_ATTEMPT" });
                }
            }

            var updatedLeave = await _repository.UpdateAsync(id, leave);
            if (updatedLeave == null)
                return NotFound();

            return Ok(new LeaveDTO
            {
                LeaveId = updatedLeave.LeaveId,
                EmployeeId = updatedLeave.EmployeeId,
                StartDate = updatedLeave.StartDate,
                EndDate = updatedLeave.EndDate,
                LeaveType = updatedLeave.LeaveType,
                Status = updatedLeave.Status,
                Reason = updatedLeave.Reason,
                Comments = updatedLeave.Comments,
                RequestDate = updatedLeave.RequestDate,
                ApprovalDate = updatedLeave.ApprovalDate,
                ApprovedBy = updatedLeave.ApprovedBy,
                EmployeeName = updatedLeave.Employee?.FullName
            });
        }

        [HttpPut("{id}/approve")]
        [PermissionRequired(Permissions.ApproveLeaves, Permissions.ManageLeaves)]
        [RoleRequired(Roles.Manager, Roles.Admin)]
        public async Task<ActionResult<LeaveDTO>> ApproveLeave(int id, LeaveApprovalDTO approvalDto)
        {
            var existingLeave = await _repository.GetByIdAsync(id);
            if (existingLeave == null)
                return NotFound();

            existingLeave.Status = approvalDto.Status;
            existingLeave.Comments = approvalDto.Comments;
            existingLeave.ApprovalDate = DateTime.Now;
            existingLeave.ApprovedBy = User.Identity?.Name;

            var updatedLeave = await _repository.UpdateAsync(id, existingLeave);
            if (updatedLeave == null)
                return NotFound();

            return Ok(new LeaveDTO
            {
                LeaveId = updatedLeave.LeaveId,
                EmployeeId = updatedLeave.EmployeeId,
                StartDate = updatedLeave.StartDate,
                EndDate = updatedLeave.EndDate,
                LeaveType = updatedLeave.LeaveType,
                Status = updatedLeave.Status,
                Reason = updatedLeave.Reason,
                Comments = updatedLeave.Comments,
                RequestDate = updatedLeave.RequestDate,
                ApprovalDate = updatedLeave.ApprovalDate,
                ApprovedBy = updatedLeave.ApprovedBy,
                EmployeeName = updatedLeave.Employee?.FullName
            });
        }

        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManageLeaves)]
        [RoleRequired(Roles.Admin, Roles.Manager)]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}