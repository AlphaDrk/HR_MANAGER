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
    public class PayrollsController : BaseApiController
    {
        private readonly IPayrollRepository _repository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IContractRepository _contractRepository;
        private readonly ILogger<PayrollsController> _logger;

        public PayrollsController(IPayrollRepository repository, IEmployeeRepository employeeRepository, IContractRepository contractRepository, ILogger<PayrollsController> logger)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
            _contractRepository = contractRepository;
            _logger = logger;
        }

        /// <summary>
        /// Override to provide employee ID resolution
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
        [PermissionRequired(Permissions.ViewAllPayrolls, Permissions.ViewOwnPayroll)]
        public async Task<ActionResult<IEnumerable<PayrollDTO>>> GetAll([FromQuery] int? employeeId = null, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                IEnumerable<Payroll> payrolls;
                
                // DATA-LEVEL FILTERING: Apply based on permissions and roles
                if (HasRole(Roles.Admin))
                {
                    // Admin: can query all or filter by parameters
                    if (employeeId.HasValue)
                        payrolls = await _repository.GetByEmployeeIdAsync(employeeId.Value);
                    else if (startDate.HasValue && endDate.HasValue)
                        payrolls = await _repository.GetByDateRangeAsync(startDate.Value, endDate.Value);
                    else
                        payrolls = await _repository.GetAllAsync();
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: see only payrolls from employees in their department
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return Ok(new List<PayrollDTO>()); // No employee record found
                    }
                    
                    var managerEmployee = await _employeeRepository.GetEmployee(currentEmployeeId.Value);
                    if (managerEmployee == null)
                    {
                        return Ok(new List<PayrollDTO>()); // Manager employee record not found
                    }
                    
                    // Get all payrolls and filter by manager's department
                    if (employeeId.HasValue)
                        payrolls = await _repository.GetByEmployeeIdAsync(employeeId.Value);
                    else if (startDate.HasValue && endDate.HasValue)
                        payrolls = await _repository.GetByDateRangeAsync(startDate.Value, endDate.Value);
                    else
                        payrolls = await _repository.GetAllAsync();
                    
                    // Filter by manager's department
                    payrolls = payrolls.Where(p => p.Employee?.DepartmentId == managerEmployee.DepartmentId);
                }
                else if (HasPermission(Permissions.ViewOwnPayroll))
                {
                    // Employee: can ONLY see their own payrolls
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return Ok(new List<PayrollDTO>()); // No employee record found
                    }
                    
                    payrolls = await _repository.GetByEmployeeIdAsync(currentEmployeeId.Value);
                }
                else
                {
                    return StatusCode(403, new { message = "You do not have permission to view payrolls", code = "ACCESS_DENIED" });
                }

                var dtos = payrolls.Select(p => new PayrollDTO
                {
                    Id = p.Id,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = p.Employee?.FullName,
                    PayDate = p.PayDate,
                    PayPeriod = p.PayPeriod,
                    BasicSalary = p.BasicSalary,
                    Bonus = p.Bonus,
                    Overtime = p.Overtime,
                    Allowances = p.Allowances,
                    Deductions = p.Deductions,
                    TaxDeduction = p.TaxDeduction,
                    SocialSecurityDeduction = p.SocialSecurityDeduction,
                    GrossSalary = p.GrossSalary,
                    TotalDeductions = p.TotalDeductions,
                    NetSalary = p.NetSalary,
                    Status = p.Status,
                    PaymentMethod = p.PaymentMethod,
                    TransactionReference = p.TransactionReference,
                    ProcessedDate = p.ProcessedDate,
                    Notes = p.Notes
                });
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payrolls");
                return StatusCode(500, new { message = "An error occurred while retrieving payrolls", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewAllPayrolls, Permissions.ViewOwnPayroll)]
        public async Task<ActionResult<PayrollDTO>> GetById(int id)
        {
            try
            {
                var payroll = await _repository.GetByIdAsync(id);
                if (payroll == null) 
                    return NotFound(new { message = "Payroll not found", code = "NOT_FOUND" });

                // DATA-LEVEL FILTERING: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can view any payroll
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only view payrolls from employees in their department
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
                    
                    if (payroll.Employee?.DepartmentId != managerEmployee.DepartmentId)
                    {
                        return StatusCode(403, new { message = "You can only view payrolls from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllPayrolls))
                {
                    // Employee: can only view their own payrolls
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || payroll.EmployeeId != currentEmployeeId.Value)
                    {
                        return StatusCode(403, new { message = "You can only view your own payrolls", code = "ACCESS_DENIED" });
                    }
                }

                return Ok(new PayrollDTO
                {
                    Id = payroll.Id,
                    EmployeeId = payroll.EmployeeId,
                    EmployeeName = payroll.Employee?.FullName,
                    PayDate = payroll.PayDate,
                    PayPeriod = payroll.PayPeriod,
                    BasicSalary = payroll.BasicSalary,
                    Bonus = payroll.Bonus,
                    Overtime = payroll.Overtime,
                    Allowances = payroll.Allowances,
                    Deductions = payroll.Deductions,
                    TaxDeduction = payroll.TaxDeduction,
                    SocialSecurityDeduction = payroll.SocialSecurityDeduction,
                    GrossSalary = payroll.GrossSalary,
                    TotalDeductions = payroll.TotalDeductions,
                    NetSalary = payroll.NetSalary,
                    Status = payroll.Status,
                    PaymentMethod = payroll.PaymentMethod,
                    TransactionReference = payroll.TransactionReference,
                    ProcessedDate = payroll.ProcessedDate,
                    Notes = payroll.Notes
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payroll {PayrollId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the payroll", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.ManagePayrolls)]
        public async Task<ActionResult<PayrollDTO>> Create([FromBody] CreatePayrollDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                // BUSINESS LOGIC: Validate employee has active contract before generating payroll
                var employeeContracts = await _contractRepository.GetByEmployeeIdAsync(dto.EmployeeId);
                var activeContract = employeeContracts.FirstOrDefault(c => 
                    c.Status == "Active" && 
                    c.StartDate <= DateTime.Now && 
                    (c.EndDate == null || c.EndDate >= DateTime.Now));
                
                if (activeContract == null)
                {
                    return BadRequest(new { message = "Cannot generate payroll: Employee does not have an active contract", code = "NO_ACTIVE_CONTRACT" });
                }

                var payroll = new Payroll
                {
                    EmployeeId = dto.EmployeeId,
                    PayDate = dto.PayDate,
                    PayPeriod = dto.PayPeriod,
                    BasicSalary = dto.BasicSalary,
                    Bonus = dto.Bonus,
                    Overtime = dto.Overtime,
                    Allowances = dto.Allowances,
                    Deductions = dto.Deductions,
                    TaxDeduction = dto.TaxDeduction,
                    SocialSecurityDeduction = dto.SocialSecurityDeduction,
                    Status = dto.Status,
                    PaymentMethod = dto.PaymentMethod,
                    Notes = dto.Notes
                };

                var created = await _repository.CreateAsync(payroll);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, new PayrollDTO
                {
                    Id = created.Id,
                    EmployeeId = created.EmployeeId,
                    EmployeeName = created.Employee?.FullName,
                    PayDate = created.PayDate,
                    PayPeriod = created.PayPeriod,
                    BasicSalary = created.BasicSalary,
                    Bonus = created.Bonus,
                    Overtime = created.Overtime,
                    Allowances = created.Allowances,
                    Deductions = created.Deductions,
                    TaxDeduction = created.TaxDeduction,
                    SocialSecurityDeduction = created.SocialSecurityDeduction,
                    GrossSalary = created.GrossSalary,
                    TotalDeductions = created.TotalDeductions,
                    NetSalary = created.NetSalary,
                    Status = created.Status,
                    PaymentMethod = created.PaymentMethod,
                    Notes = created.Notes
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payroll");
                return StatusCode(500, new { message = "An error occurred while creating the payroll", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("{id}")]
        [PermissionRequired(Permissions.ManagePayrolls)]
        public async Task<ActionResult<PayrollDTO>> Update(int id, [FromBody] CreatePayrollDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                var payroll = new Payroll
                {
                    PayDate = dto.PayDate,
                    PayPeriod = dto.PayPeriod,
                    BasicSalary = dto.BasicSalary,
                    Bonus = dto.Bonus,
                    Overtime = dto.Overtime,
                    Allowances = dto.Allowances,
                    Deductions = dto.Deductions,
                    TaxDeduction = dto.TaxDeduction,
                    SocialSecurityDeduction = dto.SocialSecurityDeduction,
                    Status = dto.Status,
                    PaymentMethod = dto.PaymentMethod,
                    Notes = dto.Notes
                };

                var updated = await _repository.UpdateAsync(id, payroll);
                if (updated == null) 
                    return NotFound(new { message = "Payroll not found", code = "NOT_FOUND" });

                return Ok(new PayrollDTO
                {
                    Id = updated.Id,
                    EmployeeId = updated.EmployeeId,
                    EmployeeName = updated.Employee?.FullName,
                    PayDate = updated.PayDate,
                    PayPeriod = updated.PayPeriod,
                    BasicSalary = updated.BasicSalary,
                    Bonus = updated.Bonus,
                    Overtime = updated.Overtime,
                    Allowances = updated.Allowances,
                    Deductions = updated.Deductions,
                    TaxDeduction = updated.TaxDeduction,
                    SocialSecurityDeduction = updated.SocialSecurityDeduction,
                    GrossSalary = updated.GrossSalary,
                    TotalDeductions = updated.TotalDeductions,
                    NetSalary = updated.NetSalary,
                    Status = updated.Status,
                    PaymentMethod = updated.PaymentMethod,
                    TransactionReference = updated.TransactionReference,
                    ProcessedDate = updated.ProcessedDate,
                    Notes = updated.Notes
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating payroll {PayrollId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the payroll", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManagePayrolls)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result) 
                    return NotFound(new { message = "Payroll not found", code = "NOT_FOUND" });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting payroll {PayrollId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the payroll", code = "INTERNAL_ERROR" });
            }
        }
    }
}
