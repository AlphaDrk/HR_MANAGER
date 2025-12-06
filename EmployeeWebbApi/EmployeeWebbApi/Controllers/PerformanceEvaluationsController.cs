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
    public class PerformanceEvaluationsController : BaseApiController
    {
        private readonly IPerformanceEvaluationRepository _repository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ILogger<PerformanceEvaluationsController> _logger;

        public PerformanceEvaluationsController(IPerformanceEvaluationRepository repository, IEmployeeRepository employeeRepository, ILogger<PerformanceEvaluationsController> logger)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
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
        [PermissionRequired(Permissions.ViewAllEvaluations, Permissions.ViewOwnEvaluations)]
        public async Task<ActionResult<IEnumerable<PerformanceEvaluationDTO>>> GetAll()
        {
            try
            {
                var evaluations = await _repository.GetAllAsync();
                
                // DATA-LEVEL FILTERING: Apply based on permissions and roles
                if (HasRole(Roles.Admin))
                {
                    // Admin: see all evaluations
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: see only evaluations from employees in their department
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return Ok(new List<PerformanceEvaluationDTO>()); // No employee record found
                    }
                    
                    var managerEmployee = await _employeeRepository.GetEmployee(currentEmployeeId.Value);
                    if (managerEmployee == null)
                    {
                        return Ok(new List<PerformanceEvaluationDTO>()); // Manager employee record not found
                    }
                    
                    // Filter evaluations by manager's department
                    evaluations = evaluations.Where(e => e.Employee?.DepartmentId == managerEmployee.DepartmentId);
                }
                else if (HasPermission(Permissions.ViewOwnEvaluations))
                {
                    // Employee: see only their own evaluations
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                        return Ok(new List<PerformanceEvaluationDTO>());
                    evaluations = evaluations.Where(e => e.EmployeeId == currentEmployeeId.Value);
                }
                else
                {
                    return StatusCode(403, new { message = "You do not have permission to view evaluations", code = "ACCESS_DENIED" });
                }
                
                var evaluationDtos = evaluations.Select(e => new PerformanceEvaluationDTO
                {
                    EvaluationId = e.EvaluationId,
                    EmployeeId = e.EmployeeId,
                    EvaluationDate = e.EvaluationDate,
                    EvaluationPeriod = e.EvaluationPeriod,
                    PerformanceRating = e.PerformanceRating,
                    Objectives = e.Objectives,
                    Achievements = e.Achievements,
                    AreasForImprovement = e.AreasForImprovement,
                    TrainingRecommendations = e.TrainingRecommendations,
                    EvaluatorComments = e.EvaluatorComments,
                    EmployeeComments = e.EmployeeComments,
                    Status = e.Status,
                    EvaluatorId = e.EvaluatorId,
                    AcknowledgedDate = e.AcknowledgedDate,
                    EmployeeName = e.Employee?.FullName
                });

                return Ok(evaluationDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving performance evaluations");
                return StatusCode(500, new { message = "An error occurred while retrieving evaluations", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewAllEvaluations, Permissions.ViewOwnEvaluations)]
        public async Task<ActionResult<PerformanceEvaluationDTO>> GetById(int id)
        {
            try
            {
                var evaluation = await _repository.GetByIdAsync(id);
                if (evaluation == null)
                    return NotFound(new { message = "Evaluation not found", code = "NOT_FOUND" });

                // DATA-LEVEL FILTERING: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can view any evaluation
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only view evaluations from employees in their department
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
                    
                    if (evaluation.Employee?.DepartmentId != managerEmployee.DepartmentId)
                    {
                        return StatusCode(403, new { message = "You can only view evaluations from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllEvaluations))
                {
                    // Employee: can only view their own evaluations
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || evaluation.EmployeeId != currentEmployeeId.Value)
                        return StatusCode(403, new { message = "You can only view your own evaluations", code = "ACCESS_DENIED" });
                }

                var evaluationDto = new PerformanceEvaluationDTO
                {
                    EvaluationId = evaluation.EvaluationId,
                    EmployeeId = evaluation.EmployeeId,
                    EvaluationDate = evaluation.EvaluationDate,
                    EvaluationPeriod = evaluation.EvaluationPeriod,
                    PerformanceRating = evaluation.PerformanceRating,
                    Objectives = evaluation.Objectives,
                    Achievements = evaluation.Achievements,
                    AreasForImprovement = evaluation.AreasForImprovement,
                    TrainingRecommendations = evaluation.TrainingRecommendations,
                    EvaluatorComments = evaluation.EvaluatorComments,
                    EmployeeComments = evaluation.EmployeeComments,
                    Status = evaluation.Status,
                    EvaluatorId = evaluation.EvaluatorId,
                    AcknowledgedDate = evaluation.AcknowledgedDate,
                    EmployeeName = evaluation.Employee?.FullName
                };

                return Ok(evaluationDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving evaluation {EvaluationId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the evaluation", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("employee/{employeeId}")]
        [PermissionRequired(Permissions.ViewAllEvaluations, Permissions.ViewOwnEvaluations)]
        public async Task<ActionResult<IEnumerable<PerformanceEvaluationDTO>>> GetByEmployeeId(int employeeId)
        {
            try
            {
                // SECURITY: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can view any employee's evaluations
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only view evaluations from employees in their department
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
                        return StatusCode(403, new { message = "You can only view evaluations from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllEvaluations))
                {
                    // Employee: can only view their own evaluations
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || employeeId != currentEmployeeId.Value)
                    {
                        return StatusCode(403, new { message = "You can only view your own evaluations", code = "ACCESS_DENIED" });
                    }
                }

                var evaluations = await _repository.GetByEmployeeIdAsync(employeeId);
                
                var evaluationDtos = evaluations.Select(e => new PerformanceEvaluationDTO
                {
                    EvaluationId = e.EvaluationId,
                    EmployeeId = e.EmployeeId,
                    EvaluationDate = e.EvaluationDate,
                    EvaluationPeriod = e.EvaluationPeriod,
                    PerformanceRating = e.PerformanceRating,
                    Objectives = e.Objectives,
                    Achievements = e.Achievements,
                    AreasForImprovement = e.AreasForImprovement,
                    TrainingRecommendations = e.TrainingRecommendations,
                    EvaluatorComments = e.EvaluatorComments,
                    EmployeeComments = e.EmployeeComments,
                    Status = e.Status,
                    EvaluatorId = e.EvaluatorId,
                    AcknowledgedDate = e.AcknowledgedDate,
                    EmployeeName = e.Employee?.FullName
                });

                return Ok(evaluationDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving evaluations for employee {EmployeeId}", employeeId);
                return StatusCode(500, new { message = "An error occurred while retrieving evaluations", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.ManageEvaluations)]
        public async Task<ActionResult<PerformanceEvaluationDTO>> Create([FromBody] PerformanceEvaluation evaluation)
        {
            try
            {
                if (evaluation == null)
                    return BadRequest(new { message = "Evaluation data is required", code = "INVALID_DATA" });

                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                // Set EvaluationDate if not provided
                if (evaluation.EvaluationDate == default(DateTime))
                    evaluation.EvaluationDate = DateTime.Now;

                // Set Status if not provided
                if (string.IsNullOrWhiteSpace(evaluation.Status))
                    evaluation.Status = "Draft";

                // Set EvaluatorId if not provided
                if (string.IsNullOrWhiteSpace(evaluation.EvaluatorId))
                    evaluation.EvaluatorId = User.Identity?.Name;

                var createdEvaluation = await _repository.CreateAsync(evaluation);
                
                return CreatedAtAction(nameof(GetById), new { id = createdEvaluation.EvaluationId }, 
                    new PerformanceEvaluationDTO
                    {
                        EvaluationId = createdEvaluation.EvaluationId,
                        EmployeeId = createdEvaluation.EmployeeId,
                        EvaluationDate = createdEvaluation.EvaluationDate,
                        EvaluationPeriod = createdEvaluation.EvaluationPeriod,
                        PerformanceRating = createdEvaluation.PerformanceRating,
                        Objectives = createdEvaluation.Objectives,
                        Achievements = createdEvaluation.Achievements,
                        AreasForImprovement = createdEvaluation.AreasForImprovement,
                        TrainingRecommendations = createdEvaluation.TrainingRecommendations,
                        EvaluatorComments = createdEvaluation.EvaluatorComments,
                        Status = createdEvaluation.Status,
                        EvaluatorId = createdEvaluation.EvaluatorId
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating performance evaluation");
                return StatusCode(500, new { message = "An error occurred while creating the evaluation", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("{id}")]
        [PermissionRequired(Permissions.ManageEvaluations)]
        public async Task<ActionResult<PerformanceEvaluationDTO>> Update(int id, UpdateEvaluationDTO updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                var existingEvaluation = await _repository.GetByIdAsync(id);
                if (existingEvaluation == null)
                    return NotFound(new { message = "Evaluation not found", code = "NOT_FOUND" });

                if (updateDto.PerformanceRating.HasValue)
                    existingEvaluation.PerformanceRating = updateDto.PerformanceRating.Value;
                if (updateDto.Objectives != null)
                    existingEvaluation.Objectives = updateDto.Objectives;
                if (updateDto.Achievements != null)
                    existingEvaluation.Achievements = updateDto.Achievements;
                if (updateDto.AreasForImprovement != null)
                    existingEvaluation.AreasForImprovement = updateDto.AreasForImprovement;
                if (updateDto.TrainingRecommendations != null)
                    existingEvaluation.TrainingRecommendations = updateDto.TrainingRecommendations;
                if (updateDto.EvaluatorComments != null)
                    existingEvaluation.EvaluatorComments = updateDto.EvaluatorComments;
                if (updateDto.Status != null)
                    existingEvaluation.Status = updateDto.Status;

                var updatedEvaluation = await _repository.UpdateAsync(id, existingEvaluation);
                if (updatedEvaluation == null)
                    return NotFound(new { message = "Evaluation not found", code = "NOT_FOUND" });

                return Ok(new PerformanceEvaluationDTO
                {
                    EvaluationId = updatedEvaluation.EvaluationId,
                    EmployeeId = updatedEvaluation.EmployeeId,
                    EvaluationDate = updatedEvaluation.EvaluationDate,
                    EvaluationPeriod = updatedEvaluation.EvaluationPeriod,
                    PerformanceRating = updatedEvaluation.PerformanceRating,
                    Objectives = updatedEvaluation.Objectives,
                    Achievements = updatedEvaluation.Achievements,
                    AreasForImprovement = updatedEvaluation.AreasForImprovement,
                    TrainingRecommendations = updatedEvaluation.TrainingRecommendations,
                    EvaluatorComments = updatedEvaluation.EvaluatorComments,
                    EmployeeComments = updatedEvaluation.EmployeeComments,
                    Status = updatedEvaluation.Status,
                    EvaluatorId = updatedEvaluation.EvaluatorId,
                    AcknowledgedDate = updatedEvaluation.AcknowledgedDate,
                    EmployeeName = updatedEvaluation.Employee?.FullName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating evaluation {EvaluationId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the evaluation", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost("{id}/acknowledge")]
        [PermissionRequired(Permissions.ViewOwnEvaluations)]
        public async Task<ActionResult<PerformanceEvaluationDTO>> AcknowledgeEvaluation(int id, EmployeeEvaluationResponseDTO responseDto)
        {
            try
            {
                var existingEvaluation = await _repository.GetByIdAsync(id);
                if (existingEvaluation == null)
                    return NotFound(new { message = "Evaluation not found", code = "NOT_FOUND" });

                existingEvaluation.EmployeeComments = responseDto.EmployeeComments;
                existingEvaluation.Status = "Acknowledged";
                existingEvaluation.AcknowledgedDate = DateTime.Now;

                var updatedEvaluation = await _repository.UpdateAsync(id, existingEvaluation);
                if (updatedEvaluation == null)
                    return NotFound(new { message = "Evaluation not found", code = "NOT_FOUND" });

                return Ok(new PerformanceEvaluationDTO
                {
                    EvaluationId = updatedEvaluation.EvaluationId,
                    EmployeeId = updatedEvaluation.EmployeeId,
                    EvaluationDate = updatedEvaluation.EvaluationDate,
                    EvaluationPeriod = updatedEvaluation.EvaluationPeriod,
                    PerformanceRating = updatedEvaluation.PerformanceRating,
                    Objectives = updatedEvaluation.Objectives,
                    Achievements = updatedEvaluation.Achievements,
                    AreasForImprovement = updatedEvaluation.AreasForImprovement,
                    TrainingRecommendations = updatedEvaluation.TrainingRecommendations,
                    EvaluatorComments = updatedEvaluation.EvaluatorComments,
                    EmployeeComments = updatedEvaluation.EmployeeComments,
                    Status = updatedEvaluation.Status,
                    EvaluatorId = updatedEvaluation.EvaluatorId,
                    AcknowledgedDate = updatedEvaluation.AcknowledgedDate,
                    EmployeeName = updatedEvaluation.Employee?.FullName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error acknowledging evaluation {EvaluationId}", id);
                return StatusCode(500, new { message = "An error occurred while acknowledging the evaluation", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManageEvaluations)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Evaluation not found", code = "NOT_FOUND" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting evaluation {EvaluationId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the evaluation", code = "INTERNAL_ERROR" });
            }
        }
    }
}
