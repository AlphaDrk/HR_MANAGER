using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmployeeWebbApi.Repositories;
using EmployeeWebbApi.DTO;
using EmployeeWebbApi.Authorization;
using MesClasses.Models;
using System.Security.Claims;

namespace EmployeeWebbApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationRepository _repository;
        private readonly ILogger<NotificationsController> _logger;

        public NotificationsController(INotificationRepository repository, ILogger<NotificationsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Get current user ID from JWT claims
        /// </summary>
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                return userId;
            
            // Try alternative claim names if available
            var altClaim = User.FindFirst("sub") ?? User.FindFirst("id");
            if (altClaim != null && int.TryParse(altClaim.Value, out int altUserId))
                return altUserId;
                
            return null;
        }

        [HttpGet]
        [PermissionRequired(Permissions.ViewNotifications)]
        public async Task<ActionResult<IEnumerable<NotificationDTO>>> GetAll([FromQuery] int? employeeId = null, [FromQuery] bool unreadOnly = false)
        {
            try
            {
                IEnumerable<Notification> notifications;
                if (unreadOnly)
                    notifications = await _repository.GetUnreadAsync(employeeId);
                else if (employeeId.HasValue)
                    notifications = await _repository.GetByEmployeeIdAsync(employeeId);
                else
                    notifications = await _repository.GetAllAsync();

                var dtos = notifications.Select(n => new NotificationDTO
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    Date = n.Date,
                    IsRead = n.IsRead,
                    EmployeeId = n.EmployeeId,
                    EmployeeName = n.Employee?.FullName,
                    DeliveryMethod = n.DeliveryMethod,
                    Type = n.Type,
                    Priority = n.Priority,
                    Category = n.Category,
                    ActionUrl = n.ActionUrl,
                    ExpiresAt = n.ExpiresAt
                });
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notifications");
                return StatusCode(500, new { message = "An error occurred while retrieving notifications", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewNotifications)]
        public async Task<ActionResult<NotificationDTO>> GetById(int id)
        {
            try
            {
                var notification = await _repository.GetByIdAsync(id);
                if (notification == null) 
                    return NotFound(new { message = "Notification not found", code = "NOT_FOUND" });

                return Ok(new NotificationDTO
                {
                    Id = notification.Id,
                    Title = notification.Title,
                    Message = notification.Message,
                    Date = notification.Date,
                    IsRead = notification.IsRead,
                    EmployeeId = notification.EmployeeId,
                    EmployeeName = notification.Employee?.FullName,
                    DeliveryMethod = notification.DeliveryMethod,
                    Type = notification.Type,
                    Priority = notification.Priority,
                    Category = notification.Category,
                    ActionUrl = notification.ActionUrl,
                    ExpiresAt = notification.ExpiresAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notification {NotificationId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the notification", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.ManageNotifications)]
        public async Task<ActionResult<NotificationDTO>> Create([FromBody] CreateNotificationDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                var notification = new Notification
                {
                    Title = dto.Title,
                    Message = dto.Message,
                    EmployeeId = dto.EmployeeId,
                    Date = DateTime.Now,
                    IsRead = false,
                    DeliveryMethod = dto.DeliveryMethod ?? "InApp",
                    Type = dto.Type ?? "Info",
                    Priority = dto.Priority ?? "Normal",
                    Category = dto.Category,
                    ActionUrl = dto.ActionUrl,
                    ExpiresAt = dto.ExpiresAt
                };

                var created = await _repository.CreateAsync(notification);
                
                // FUTURE: Handle email/SMS delivery based on DeliveryMethod
                // For now, log that DeliveryMethod was received
                if (created.DeliveryMethod != "InApp")
                {
                    _logger.LogInformation($"Notification {created.Id} created with DeliveryMethod: {created.DeliveryMethod}. Email/SMS delivery not yet implemented.");
                    // TODO: Call email service for "Email" or "All" methods
                    // TODO: Call SMS service for "SMS" or "All" methods
                }
                
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, new NotificationDTO
                {
                    Id = created.Id,
                    Title = created.Title,
                    Message = created.Message,
                    Date = created.Date,
                    IsRead = created.IsRead,
                    EmployeeId = created.EmployeeId,
                    DeliveryMethod = created.DeliveryMethod,
                    Type = created.Type,
                    Priority = created.Priority,
                    Category = created.Category,
                    ActionUrl = created.ActionUrl,
                    ExpiresAt = created.ExpiresAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating notification");
                return StatusCode(500, new { message = "An error occurred while creating the notification", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("{id}/read")]
        [PermissionRequired(Permissions.ViewNotifications)]
        public async Task<ActionResult> MarkAsRead(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (!currentUserId.HasValue)
                {
                    _logger.LogWarning("MarkAsRead called but current user ID could not be determined");
                    return Unauthorized(new { message = "Could not determine current user", code = "AUTH_ERROR" });
                }

                // Pass current user ID to repository so it marks as read for this user only
                var result = await _repository.MarkAsReadAsync(id, currentUserId.Value);
                if (!result) 
                    return NotFound(new { message = "Notification not found", code = "NOT_FOUND" });
                return Ok(new { message = "Notification marked as read" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking notification {NotificationId} as read", id);
                return StatusCode(500, new { message = "An error occurred while updating the notification", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManageNotifications)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result) 
                    return NotFound(new { message = "Notification not found", code = "NOT_FOUND" });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting notification {NotificationId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the notification", code = "INTERNAL_ERROR" });
            }
        }
    }
}
