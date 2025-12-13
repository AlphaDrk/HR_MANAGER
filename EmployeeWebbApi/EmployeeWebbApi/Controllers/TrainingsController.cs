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
    public class TrainingsController : ControllerBase
    {
        private readonly ITrainingRepository _repository;
        private readonly ILogger<TrainingsController> _logger;

        public TrainingsController(ITrainingRepository repository, ILogger<TrainingsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        [HttpGet]
        [PermissionRequired(Permissions.ViewTrainings)]
        public async Task<ActionResult<IEnumerable<TrainingDTO>>> GetAll()
        {
            try
            {
                var trainings = await _repository.GetAllAsync();
                var trainingDtos = trainings.Select(t => new TrainingDTO
                {
                    TrainingId = t.TrainingId,
                    Title = t.Title,
                    Description = t.Description,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate,
                    Trainer = t.Trainer,
                    Location = t.Location,
                    Cost = t.Cost,
                    MaxParticipants = t.MaxParticipants,
                    CurrentParticipants = t.Participants?.Count ?? 0,
                    ManagerUserId = t.ManagerUserId
                });

                return Ok(trainingDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving trainings");
                return StatusCode(500, new { message = "An error occurred while retrieving trainings", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewTrainings)]
        public async Task<ActionResult<TrainingDTO>> GetById(int id)
        {
            try
            {
                var training = await _repository.GetByIdAsync(id);
                if (training == null)
                    return NotFound(new { message = "Training not found", code = "NOT_FOUND" });

                var trainingDto = new TrainingDTO
                {
                    TrainingId = training.TrainingId,
                    Title = training.Title,
                    Description = training.Description,
                    StartDate = training.StartDate,
                    EndDate = training.EndDate,
                    Trainer = training.Trainer,
                    Location = training.Location,
                    Cost = training.Cost,
                    MaxParticipants = training.MaxParticipants,
                    CurrentParticipants = training.Participants?.Count ?? 0,
                    ManagerUserId = training.ManagerUserId
                };

                return Ok(trainingDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving training {TrainingId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the training", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.ManageTrainings)]
        public async Task<ActionResult<TrainingDTO>> Create([FromBody] CreateTrainingDTO createDto)
        {
            try
            {
                if (createDto == null)
                    return BadRequest(new { message = "Training data is required", code = "INVALID_DATA" });

                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                // Additional validation
                if (createDto.EndDate < createDto.StartDate)
                    return BadRequest(new { message = "End date must be after or equal to start date", code = "INVALID_DATE_RANGE" });

                if (createDto.MaxParticipants < 0)
                    return BadRequest(new { message = "Max participants cannot be negative. Use 0 for unlimited capacity.", code = "INVALID_CAPACITY" });

                // Map DTO to model
                var training = new Training
                {
                    Title = createDto.Title,
                    Description = createDto.Description,
                    StartDate = createDto.StartDate,
                    EndDate = createDto.EndDate,
                    Trainer = createDto.Trainer,
                    Location = createDto.Location,
                    Cost = createDto.Cost,
                    MaxParticipants = createDto.MaxParticipants,
                    ManagerUserId = createDto.ManagerUserId,
                    DeliveryMethod = createDto.DeliveryMethod,
                    Category = createDto.Category
                };

                var createdTraining = await _repository.CreateAsync(training);
                
                return CreatedAtAction(nameof(GetById), new { id = createdTraining.TrainingId }, 
                    new TrainingDTO
                    {
                        TrainingId = createdTraining.TrainingId,
                        Title = createdTraining.Title,
                        Description = createdTraining.Description,
                        StartDate = createdTraining.StartDate,
                        EndDate = createdTraining.EndDate,
                        Trainer = createdTraining.Trainer,
                        Location = createdTraining.Location,
                        Cost = createdTraining.Cost,
                        MaxParticipants = createdTraining.MaxParticipants,
                        CurrentParticipants = 0,
                        ManagerUserId = createdTraining.ManagerUserId
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating training");
                return StatusCode(500, new { message = "An error occurred while creating the training", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost("{id}/register")]
        [PermissionRequired(Permissions.ManageTrainings, Permissions.RegisterForTraining)]
        public async Task<ActionResult> RegisterParticipant(int id, [FromBody] int employeeId)
        {
            try
            {
                if (employeeId <= 0)
                {
                    return BadRequest(new { message = "Invalid employee ID", code = "INVALID_EMPLOYEE_ID" });
                }

                // Check if training exists
                var training = await _repository.GetByIdAsync(id);
                if (training == null)
                {
                    return NotFound(new { message = "Training not found", code = "TRAINING_NOT_FOUND" });
                }

                // Check if employee exists
                var employeeExists = await _repository.EmployeeExistsAsync(employeeId);
                if (!employeeExists)
                {
                    return NotFound(new { message = "Employee not found", code = "EMPLOYEE_NOT_FOUND" });
                }

                // Check if already registered
                var alreadyRegistered = await _repository.IsParticipantRegisteredAsync(id, employeeId);
                if (alreadyRegistered)
                {
                    return Conflict(new { message = "Employee is already registered for this training", code = "ALREADY_REGISTERED" });
                }

                // Check if training is full (MaxParticipants = 0 means unlimited)
                if (training.MaxParticipants > 0)
                {
                    var participantCount = training.Participants?.Count ?? 0;
                    if (participantCount >= training.MaxParticipants)
                    {
                        return Conflict(new { message = $"Training is full. Maximum capacity: {training.MaxParticipants}", code = "TRAINING_FULL" });
                    }
                }

                var participant = new TrainingParticipant
                {
                    TrainingId = id,
                    EmployeeId = employeeId,
                    RegistrationDate = DateTime.Now,
                    Status = "Registered"
                };

                var result = await _repository.RegisterParticipantAsync(participant);
                if (!result)
                {
                    return BadRequest(new { message = "Failed to register participant", code = "REGISTRATION_FAILED" });
                }

                return Ok(new { message = "Employee successfully registered for training", trainingId = id, employeeId = employeeId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering participant for training {TrainingId}", id);
                return StatusCode(500, new { message = "An error occurred while registering the participant", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("participant/{participantId}")]
        [PermissionRequired(Permissions.ManageTrainings)]
        public async Task<ActionResult> UpdateParticipantStatus(int participantId, [FromBody] string status)
        {
            try
            {
                var result = await _repository.UpdateParticipantStatusAsync(participantId, status);
                if (!result)
                    return NotFound(new { message = "Participant not found", code = "NOT_FOUND" });

                return Ok(new { message = "Participant status updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating participant status {ParticipantId}", participantId);
                return StatusCode(500, new { message = "An error occurred while updating participant status", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("{id}")]
        [PermissionRequired(Permissions.ManageTrainings)]
        public async Task<ActionResult<TrainingDTO>> Update(int id, [FromBody] Training training)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                // Additional validation
                if (training.EndDate < training.StartDate)
                    return BadRequest(new { message = "End date must be after or equal to start date", code = "INVALID_DATE_RANGE" });

                if (training.MaxParticipants < 0)
                    return BadRequest(new { message = "Max participants cannot be negative. Use 0 for unlimited capacity.", code = "INVALID_CAPACITY" });

                var updated = await _repository.UpdateAsync(id, training);
                if (updated == null)
                    return NotFound(new { message = "Training not found", code = "NOT_FOUND" });

                return Ok(new TrainingDTO
                {
                    TrainingId = updated.TrainingId,
                    Title = updated.Title,
                    Description = updated.Description,
                    StartDate = updated.StartDate,
                    EndDate = updated.EndDate,
                    Trainer = updated.Trainer,
                    Location = updated.Location,
                    Cost = updated.Cost,
                    MaxParticipants = updated.MaxParticipants,
                    CurrentParticipants = updated.Participants?.Count ?? 0
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating training {TrainingId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the training", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}/participants")]
        [PermissionRequired(Permissions.ViewTrainings)]
        public async Task<ActionResult<IEnumerable<TrainingParticipantDTO>>> GetParticipants(int id)
        {
            try
            {
                var training = await _repository.GetByIdAsync(id);
                if (training == null)
                    return NotFound(new { message = "Training not found", code = "NOT_FOUND" });

                var participants = training.Participants?.Select(p => new TrainingParticipantDTO
                {
                    TrainingParticipantId = p.TrainingParticipantId,
                    TrainingId = p.TrainingId,
                    EmployeeId = p.EmployeeId,
                    Status = p.Status,
                    EmployeeName = p.Employee?.FullName,
                    TrainingTitle = training.Title
                }).ToList() ?? new List<TrainingParticipantDTO>();

                return Ok(participants);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving participants for training {TrainingId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving participants", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost("{trainingId}/participants/{employeeId}")]
        [PermissionRequired(Permissions.ManageTrainings)]
        public async Task<ActionResult> AddParticipant(int trainingId, int employeeId)
        {
            try
            {
                var training = await _repository.GetByIdAsync(trainingId);
                if (training == null)
                    return NotFound(new { message = "Training not found", code = "TRAINING_NOT_FOUND" });

                // Check if employee already enrolled
                if (training.Participants?.Any(p => p.EmployeeId == employeeId) == true)
                    return Conflict(new { message = "Employee already enrolled in this training", code = "ALREADY_REGISTERED" });

                // Check capacity
                if (training.Participants?.Count >= training.MaxParticipants)
                    return Conflict(new { message = $"Training is at maximum capacity ({training.MaxParticipants})", code = "TRAINING_FULL" });

                // Add participant
                var participant = new TrainingParticipant
                {
                    TrainingId = trainingId,
                    EmployeeId = employeeId,
                    Status = "Registered"
                };

                await _repository.AddParticipantAsync(participant);
                return Ok(new { message = "Employee added to training successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding participant to training {TrainingId}", trainingId);
                return StatusCode(500, new { message = "An error occurred while adding participant", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{trainingId}/participants/{employeeId}")]
        [PermissionRequired(Permissions.ManageTrainings)]
        public async Task<ActionResult> RemoveParticipant(int trainingId, int employeeId)
        {
            try
            {
                var training = await _repository.GetByIdAsync(trainingId);
                if (training == null)
                    return NotFound(new { message = "Training not found", code = "TRAINING_NOT_FOUND" });

                var participant = training.Participants?.FirstOrDefault(p => p.EmployeeId == employeeId);
                if (participant == null)
                    return NotFound(new { message = "Participant not found", code = "PARTICIPANT_NOT_FOUND" });

                await _repository.RemoveParticipantAsync(participant.TrainingParticipantId);
                return Ok(new { message = "Employee removed from training successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing participant from training {TrainingId}", trainingId);
                return StatusCode(500, new { message = "An error occurred while removing participant", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManageTrainings)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Training not found", code = "NOT_FOUND" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting training {TrainingId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the training", code = "INTERNAL_ERROR" });
            }
        }
    }
}
