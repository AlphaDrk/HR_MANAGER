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
    public class DocumentsController : BaseApiController
    {
        private readonly IDocumentRepository _repository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<DocumentsController> _logger;

        public DocumentsController(
            IDocumentRepository repository,
            IEmployeeRepository employeeRepository,
            IWebHostEnvironment environment,
            ILogger<DocumentsController> logger)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
            _environment = environment;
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
        [PermissionRequired(Permissions.ViewAllDocuments, Permissions.ViewOwnDocuments)]
        public async Task<ActionResult<IEnumerable<DocumentDTO>>> GetAll([FromQuery] string? type = null)
        {
            try
            {
                IEnumerable<Document> documents;
                if (!string.IsNullOrEmpty(type))
                    documents = await _repository.GetByTypeAsync(type);
                else
                    documents = await _repository.GetAllAsync();

                // DATA-LEVEL FILTERING: Apply based on permissions and roles
                if (HasRole(Roles.Admin))
                {
                    // Admin: see all documents
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: see only documents from employees in their department
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return Ok(new List<DocumentDTO>()); // No employee record found
                    }
                    
                    var managerEmployee = await _employeeRepository.GetEmployee(currentEmployeeId.Value);
                    if (managerEmployee == null)
                    {
                        return Ok(new List<DocumentDTO>()); // Manager employee record not found
                    }
                    
                    // Filter documents by manager's department
                    documents = documents.Where(d => d.Employee?.DepartmentId == managerEmployee.DepartmentId);
                }
                else if (HasPermission(Permissions.ViewOwnDocuments))
                {
                    // Employee: see only their own documents
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                        return Ok(new List<DocumentDTO>());
                    documents = documents.Where(d => d.EmployeeId == currentEmployeeId.Value);
                }
                else
                {
                    return StatusCode(403, new { message = "You do not have permission to view documents", code = "ACCESS_DENIED" });
                }

                var dtos = documents.Select(d => new DocumentDTO
                {
                    Id = d.Id,
                    FileName = d.FileName,
                    FilePath = d.FilePath,
                    Type = d.Type,
                    EmployeeId = d.EmployeeId,
                    EmployeeName = d.Employee?.FullName,
                    UploadedAt = d.UploadedAt
                });
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving documents");
                return StatusCode(500, new { message = "An error occurred while retrieving documents", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}")]
        [PermissionRequired(Permissions.ViewAllDocuments, Permissions.ViewOwnDocuments)]
        public async Task<ActionResult<DocumentDTO>> GetById(int id)
        {
            try
            {
                var document = await _repository.GetByIdAsync(id);
                if (document == null) 
                    return NotFound(new { message = "Document not found", code = "NOT_FOUND" });

                // DATA-LEVEL FILTERING: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can view any document
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only view documents from employees in their department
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
                    
                    if (document.Employee?.DepartmentId != managerEmployee.DepartmentId)
                    {
                        return StatusCode(403, new { message = "You can only view documents from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllDocuments))
                {
                    // Employee: can only view their own documents
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || document.EmployeeId != currentEmployeeId.Value)
                        return StatusCode(403, new { message = "You can only view your own documents", code = "ACCESS_DENIED" });
                }

                return Ok(new DocumentDTO
                {
                    Id = document.Id,
                    FileName = document.FileName,
                    FilePath = document.FilePath,
                    Type = document.Type,
                    EmployeeId = document.EmployeeId,
                    EmployeeName = document.Employee?.FullName,
                    UploadedAt = document.UploadedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving document {DocumentId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the document", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("employee/{employeeId}")]
        [PermissionRequired(Permissions.ViewAllDocuments, Permissions.ViewOwnDocuments)]
        public async Task<ActionResult<IEnumerable<DocumentDTO>>> GetByEmployee(int employeeId)
        {
            try
            {
                // SECURITY: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can view any employee's documents
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only view documents from employees in their department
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
                        return StatusCode(403, new { message = "You can only view documents from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllDocuments))
                {
                    // Employee: can only view their own documents
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || employeeId != currentEmployeeId.Value)
                    {
                        return StatusCode(403, new { message = "You can only view your own documents", code = "ACCESS_DENIED" });
                    }
                }

                var documents = await _repository.GetByEmployeeIdAsync(employeeId);
                var dtos = documents.Select(d => new DocumentDTO
                {
                    Id = d.Id,
                    FileName = d.FileName,
                    FilePath = d.FilePath,
                    Type = d.Type,
                    EmployeeId = d.EmployeeId,
                    EmployeeName = d.Employee?.FullName,
                    UploadedAt = d.UploadedAt
                });
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving documents for employee {EmployeeId}", employeeId);
                return StatusCode(500, new { message = "An error occurred while retrieving documents", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPost("upload")]
        [RequestSizeLimit(10 * 1024 * 1024)] // 10MB limit
        [PermissionRequired(Permissions.ManageDocuments)]
        public async Task<ActionResult<DocumentDTO>> UploadFile([FromForm] IFormFile file, [FromForm] int employeeId, [FromForm] string type, [FromForm] string? description)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "No file uploaded", code = "NO_FILE" });

                // Validate file size (10MB)
                if (file.Length > 10 * 1024 * 1024)
                    return BadRequest(new { message = "File size exceeds 10MB limit", code = "FILE_TOO_LARGE" });

                // SECURITY: Validate file extension - only allow safe document types
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt", ".jpg", ".jpeg", ".png", ".gif" };
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest(new { 
                        message = $"File type '{fileExtension}' not allowed. Allowed types: {string.Join(", ", allowedExtensions)}", 
                        code = "INVALID_FILE_TYPE" 
                    });
                }

                // SECURITY: Validate MIME type matches extension
                var allowedMimeTypes = new Dictionary<string, string[]>
                {
                    { ".pdf", new[] { "application/pdf" } },
                    { ".doc", new[] { "application/msword" } },
                    { ".docx", new[] { "application/vnd.openxmlformats-officedocument.wordprocessingml.document" } },
                    { ".xls", new[] { "application/vnd.ms-excel" } },
                    { ".xlsx", new[] { "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" } },
                    { ".txt", new[] { "text/plain" } },
                    { ".jpg", new[] { "image/jpeg" } },
                    { ".jpeg", new[] { "image/jpeg" } },
                    { ".png", new[] { "image/png" } },
                    { ".gif", new[] { "image/gif" } }
                };

                if (allowedMimeTypes.TryGetValue(fileExtension, out var validMimeTypes))
                {
                    if (!validMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
                    {
                        _logger.LogWarning("MIME type mismatch: Extension={Extension}, ContentType={ContentType}", fileExtension, file.ContentType);
                        return BadRequest(new { 
                            message = "File content type does not match extension", 
                            code = "MIME_TYPE_MISMATCH" 
                        });
                    }
                }

                // Create uploads directory if it doesn't exist
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "documents");
                Directory.CreateDirectory(uploadsFolder);

                // Generate unique filename
                var uniqueFileName = $"{employeeId}_{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save file to disk
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Create document record
                var document = new Document
                {
                    FileName = file.FileName,
                    FilePath = $"/uploads/documents/{uniqueFileName}",
                    FileExtension = fileExtension,
                    FileSize = file.Length,
                    Type = type,
                    Description = description,
                    EmployeeId = employeeId,
                    UploadedAt = DateTime.Now,
                    UploadedBy = User.Identity?.Name,
                    Status = "Active",
                    Version = "1.0"
                };

                var created = await _repository.CreateAsync(document);
                
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, new DocumentDTO
                {
                    Id = created.Id,
                    FileName = created.FileName,
                    FilePath = created.FilePath,
                    Type = created.Type,
                    EmployeeId = created.EmployeeId,
                    UploadedAt = created.UploadedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading document");
                return StatusCode(500, new { message = $"Error uploading file: {ex.Message}", code = "UPLOAD_ERROR" });
            }
        }

        [HttpPost]
        [PermissionRequired(Permissions.ManageDocuments)]
        public async Task<ActionResult<DocumentDTO>> Create([FromBody] CreateDocumentDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                // SECURITY: Prevent ID spoofing - non-admin users can only create documents for themselves
                if (!HasPermission(Permissions.ViewAllDocuments))
                {
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return StatusCode(403, new { message = "Employee record not found", code = "NO_EMPLOYEE_RECORD" });
                    }
                    
                    if (dto.EmployeeId != currentEmployeeId.Value)
                    {
                        return StatusCode(403, new { message = "You can only create documents for yourself", code = "ID_SPOOFING_ATTEMPT" });
                    }
                }

                var document = new Document
                {
                    FileName = dto.FileName,
                    FilePath = dto.FilePath,
                    Type = dto.Type,
                    EmployeeId = dto.EmployeeId,
                    UploadedAt = DateTime.Now
                };

                var created = await _repository.CreateAsync(document);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, new DocumentDTO
                {
                    Id = created.Id,
                    FileName = created.FileName,
                    FilePath = created.FilePath,
                    Type = created.Type,
                    EmployeeId = created.EmployeeId,
                    UploadedAt = created.UploadedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating document");
                return StatusCode(500, new { message = "An error occurred while creating the document", code = "INTERNAL_ERROR" });
            }
        }

        [HttpPut("{id}")]
        [PermissionRequired(Permissions.ManageDocuments)]
        public async Task<ActionResult<DocumentDTO>> Update(int id, [FromBody] CreateDocumentDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { message = "Validation failed", code = "VALIDATION_ERROR", errors = ModelState });

                // Fetch existing document to check ownership
                var existingDocument = await _repository.GetByIdAsync(id);
                if (existingDocument == null)
                    return NotFound();

                // SECURITY: Prevent ID spoofing - non-admin users can only update their own documents
                if (!HasPermission(Permissions.ViewAllDocuments))
                {
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue)
                    {
                        return StatusCode(403, new { message = "Employee record not found", code = "NO_EMPLOYEE_RECORD" });
                    }
                    
                    // Check both existing and new employeeId to prevent changing ownership
                    if (existingDocument.EmployeeId != currentEmployeeId.Value || dto.EmployeeId != currentEmployeeId.Value)
                    {
                        return StatusCode(403, new { message = "You can only update your own documents", code = "ID_SPOOFING_ATTEMPT" });
                    }
                }

                var document = new Document
                {
                    FileName = dto.FileName,
                    FilePath = dto.FilePath,
                    Type = dto.Type
                };

                var updated = await _repository.UpdateAsync(id, document);
                if (updated == null) 
                    return NotFound(new { message = "Document not found", code = "NOT_FOUND" });

                return Ok(new DocumentDTO
                {
                    Id = updated.Id,
                    FileName = updated.FileName,
                    FilePath = updated.FilePath,
                    Type = updated.Type,
                    EmployeeId = updated.EmployeeId,
                    UploadedAt = updated.UploadedAt
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating document {DocumentId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the document", code = "INTERNAL_ERROR" });
            }
        }

        [HttpDelete("{id}")]
        [PermissionRequired(Permissions.ManageDocuments)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result) 
                    return NotFound(new { message = "Document not found", code = "NOT_FOUND" });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting document {DocumentId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the document", code = "INTERNAL_ERROR" });
            }
        }

        [HttpGet("{id}/download")]
        [PermissionRequired(Permissions.ViewAllDocuments, Permissions.ViewOwnDocuments)]
        public async Task<ActionResult> Download(int id)
        {
            try
            {
                var document = await _repository.GetByIdAsync(id);
                if (document == null)
                    return NotFound(new { message = "Document not found", code = "NOT_FOUND" });

                // DATA-LEVEL FILTERING: Check access based on role
                if (HasRole(Roles.Admin))
                {
                    // Admin: can download any document
                }
                else if (HasRole(Roles.Manager))
                {
                    // Manager: can only download documents from employees in their department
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
                    
                    if (document.Employee?.DepartmentId != managerEmployee.DepartmentId)
                    {
                        return StatusCode(403, new { message = "You can only download documents from employees in your department", code = "ACCESS_DENIED" });
                    }
                }
                else if (!HasPermission(Permissions.ViewAllDocuments))
                {
                    // Employee: can only download their own documents
                    var currentEmployeeId = await GetCurrentEmployeeIdAsync();
                    if (!currentEmployeeId.HasValue || document.EmployeeId != currentEmployeeId.Value)
                        return StatusCode(403, new { message = "You can only download your own documents", code = "ACCESS_DENIED" });
                }

                // Construct full file path
                var fullPath = Path.Combine(_environment.WebRootPath, document.FilePath.TrimStart('/'));
                
                if (!System.IO.File.Exists(fullPath))
                {
                    _logger.LogWarning("Document file not found on disk: {FilePath}", fullPath);
                    return NotFound(new { message = "Document file not found", code = "FILE_NOT_FOUND" });
                }

                // Read file and return
                var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
                var contentType = GetContentType(document.FileName);
                
                return File(fileBytes, contentType, document.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading document {DocumentId}", id);
                return StatusCode(500, new { message = "An error occurred while downloading the document", code = "DOWNLOAD_ERROR" });
            }
        }

        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".txt" => "text/plain",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".zip" => "application/zip",
                ".json" => "application/json",
                ".xml" => "application/xml",
                ".csv" => "text/csv",
                _ => "application/octet-stream"
            };
        }
    }
}
