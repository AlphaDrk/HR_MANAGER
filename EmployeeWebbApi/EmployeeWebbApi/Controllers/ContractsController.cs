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
    public class ContractsController : BaseApiController
    {
        private readonly IContractRepository _repository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly EmployeeWebbApi.Services.IEmailService _emailService;
        private readonly ILogger<ContractsController> _logger;

        public ContractsController(IContractRepository repository, IEmployeeRepository employeeRepository, EmployeeWebbApi.Services.IEmailService emailService, ILogger<ContractsController> logger)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
            _emailService = emailService;
            _logger = logger;
        }

        protected new async Task<int?> GetCurrentEmployeeIdAsync()
        {
            var baseResult = await base.GetCurrentEmployeeIdAsync();
            if (baseResult.HasValue) return baseResult;
            if (string.IsNullOrEmpty(CurrentUsername)) return null;
            var employee = await _employeeRepository.GetEmployeeByUsername(CurrentUsername);
            return employee?.EmployeeId;
        }

        [HttpGet]
        [PermissionRequired(Permissions.ViewAllContracts, Permissions.ViewOwnContract)]
        public async Task<ActionResult<IEnumerable<ContractDTO>>> GetAll()
        {
            try
            {
                var contracts = await _repository.GetAllAsync();
                
                // DATA-LEVEL FILTERING: Apply based on permissions and roles
                if (HasRole(Roles.Admin))
                {
                    // Admin: see all contracts
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: see only contracts from employees in their department
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return Ok(new List<ContractDTO>()); // No employee record found
                    }
                    
                    var managerEmployee = await _employeeRepository.GetEmployee(currentEmployeeId.Value);
                    if (managerEmployee == null)
                    {
                        return Ok(new List<ContractDTO>()); // Manager employee record not found
                    }
                    
                    // Filter contracts by manager's department
                    contracts = contracts.Where(c => c.Employee?.DepartmentId == managerEmployee.DepartmentId);
                }
                else if (HasPermission(Permissions.ViewOwnContract))
                {
                    // Employee: see only their own contracts
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                        return Ok(new List<ContractDTO>());
                    contracts = contracts.Where(c => c.EmployeeId == currentEmployeeId.Value);
                }
                else
                {
                    return StatusCode(403, new { message = "You do not have permission to view contracts", code = "ACCESS_DENIED" });
                }
                
                var contractDtos = contracts.Select(c => new ContractDTO
                {
                    ContractId = c.ContractId,
                    EmployeeId = c.EmployeeId,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    Salary = c.Salary,
                    ContractType = c.ContractType,
                    ContractDetails = c.ContractDetails,
                    IsActive = c.IsActive,
                    EmployeeName = c.Employee?.FullName
                });

                return Ok(contractDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contracts");
                return StatusCode(500, new { message = "An error occurred while retrieving contracts", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewAllContracts, Permissions.ViewOwnContract)]
        public async Task<ActionResult<ContractDTO>> GetById(int id)
        {
            try
            {
                var contract = await _repository.GetByIdAsync(id);
                if (contract == null)
                    return NotFound(new { message = "Contract not found", code = "NOT_FOUND" });

                // DATA-LEVEL FILTERING: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can view any contract
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only view contracts from employees in their department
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
                    
                    if (contract.Employee?.DepartmentId != managerEmployee.DepartmentId)
                    {
                        return StatusCode(403, new { message = "You can only view contracts from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllContracts))
                {
                    // Employee: can only view their own contracts
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || contract.EmployeeId != currentEmployeeId.Value)
                        return StatusCode(403, new { message = "You can only view your own contracts", code = "ACCESS_DENIED" });
                }

                var contractDto = new ContractDTO
                {
                    ContractId = contract.ContractId,
                    EmployeeId = contract.EmployeeId,
                    StartDate = contract.StartDate,
                    EndDate = contract.EndDate,
                    Salary = contract.Salary,
                    ContractType = contract.ContractType,
                    ContractDetails = contract.ContractDetails,
                    IsActive = contract.IsActive,
                    EmployeeName = contract.Employee?.FullName
                };

                return Ok(contractDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contract {ContractId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the contract", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("employee/{employeeId}")]
        [PermissionRequired(Permissions.ViewAllContracts, Permissions.ViewOwnContract)]
        public async Task<ActionResult<IEnumerable<ContractDTO>>> GetByEmployeeId(int employeeId)
        {
            try
            {
                // SECURITY: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can view any employee's contracts
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only view contracts from employees in their department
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
                        return StatusCode(403, new { message = "You can only view contracts from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllContracts))
                {
                    // Employee: can only view their own contracts
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || employeeId != currentEmployeeId.Value)
                    {
                        return StatusCode(403, new { message = "You can only view your own contracts", code = "ACCESS_DENIED" });
                    }
                }

                var contracts = await _repository.GetByEmployeeIdAsync(employeeId);
                var contractDtos = contracts.Select(c => new ContractDTO
                {
                    ContractId = c.ContractId,
                    EmployeeId = c.EmployeeId,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    Salary = c.Salary,
                    ContractType = c.ContractType,
                    ContractDetails = c.ContractDetails,
                    IsActive = c.IsActive,
                    EmployeeName = c.Employee?.FullName
                });

                return Ok(contractDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contracts for employee {EmployeeId}", employeeId);
                return StatusCode(500, new { message = "An error occurred while retrieving contracts", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.ManageContracts)]
        public async Task<ActionResult<ContractDTO>> Create([FromBody] Contract contract)
        {
            try
            {
                if (contract == null)
                    return BadRequest(new { message = "Contract data is required", code = "INVALID_DATA" });

                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                var createdContract = await _repository.CreateAsync(contract);
                
                return CreatedAtAction(nameof(GetById), new { id = createdContract.ContractId }, 
                    new ContractDTO
                    {
                        ContractId = createdContract.ContractId,
                        EmployeeId = createdContract.EmployeeId,
                        StartDate = createdContract.StartDate,
                        EndDate = createdContract.EndDate,
                        Salary = createdContract.Salary,
                        ContractType = createdContract.ContractType,
                        ContractDetails = createdContract.ContractDetails,
                        IsActive = createdContract.IsActive
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating contract");
                return StatusCode(500, new { message = "An error occurred while creating the contract", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("{id}")]
        [PermissionRequired(Permissions.ManageContracts)]
        public async Task<ActionResult<ContractDTO>> Update(int id, UpdateContractDTO updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                var existingContract = await _repository.GetByIdAsync(id);
                if (existingContract == null)
                    return NotFound(new { message = "Contract not found", code = "NOT_FOUND" });

                if (updateDto.EndDate.HasValue)
                    existingContract.EndDate = updateDto.EndDate;
                if (updateDto.Salary.HasValue)
                    existingContract.Salary = updateDto.Salary.Value;
                if (!string.IsNullOrEmpty(updateDto.ContractType))
                    existingContract.ContractType = updateDto.ContractType;
                if (updateDto.ContractDetails != null)
                    existingContract.ContractDetails = updateDto.ContractDetails;
                if (updateDto.IsActive.HasValue)
                    existingContract.IsActive = updateDto.IsActive.Value;

                var updatedContract = await _repository.UpdateAsync(id, existingContract);
                if (updatedContract == null)
                    return NotFound(new { message = "Contract not found", code = "NOT_FOUND" });

                return Ok(new ContractDTO
                {
                    ContractId = updatedContract.ContractId,
                    EmployeeId = updatedContract.EmployeeId,
                    StartDate = updatedContract.StartDate,
                    EndDate = updatedContract.EndDate,
                    Salary = updatedContract.Salary,
                    ContractType = updatedContract.ContractType,
                    ContractDetails = updatedContract.ContractDetails,
                    IsActive = updatedContract.IsActive,
                    EmployeeName = updatedContract.Employee?.FullName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating contract {ContractId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the contract", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManageContracts)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Contract not found", code = "NOT_FOUND" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting contract {ContractId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the contract", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost("{id}/send-email")]
        [PermissionRequired(Permissions.ViewAllContracts, Permissions.ViewOwnContract)]
        public async Task<ActionResult> SendContractByEmail(int id)
        {
            try
            {
                var contract = await _repository.GetByIdAsync(id);
                if (contract == null)
                    return NotFound(new { message = "Contract not found", code = "NOT_FOUND" });

                // DATA-LEVEL FILTERING: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can send any contract
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only send contracts from employees in their department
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
                    
                    if (contract.Employee?.DepartmentId != managerEmployee.DepartmentId)
                    {
                        return StatusCode(403, new { message = "You can only send contracts from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllContracts))
                {
                    // Employee: can only send their own contracts
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || contract.EmployeeId != currentEmployeeId.Value)
                        return StatusCode(403, new { message = "You can only send your own contracts", code = "ACCESS_DENIED" });
                }

                // Get employee information
                var employee = await _employeeRepository.GetEmployee(contract.EmployeeId);
                if (employee == null)
                    return NotFound(new { message = "Employee not found", code = "EMPLOYEE_NOT_FOUND" });

                if (string.IsNullOrEmpty(employee.Email))
                    return BadRequest(new { message = "Employee email not found", code = "NO_EMAIL" });

                // Send email
                await _emailService.SendContractEmailAsync(
                    employee.Email,
                    employee.FullName,
                    contract.ContractId,
                    contract.ContractType,
                    contract.Salary,
                    contract.StartDate,
                    contract.EndDate
                );

                return Ok(new { message = "Contract email sent successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending contract email for contract {ContractId}", id);
                return StatusCode(500, new { message = "An error occurred while sending the contract email", code = "INTERNAL_ERROR" });
            }
        }
    }
}
