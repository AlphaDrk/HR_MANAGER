using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;

namespace EmployeeWebbApi.Services
{
    /// <summary>
    /// Service for handling file storage operations
    /// Stores files in wwwroot/assets directory structure
    /// </summary>
    public interface IFileStorageService
    {
        /// <summary>
        /// Save an employee photo
        /// </summary>
        Task<string> SaveEmployeePhotoAsync(int employeeId, Stream fileStream, string fileName);

        /// <summary>
        /// Save a department logo
        /// </summary>
        Task<string> SaveDepartmentLogoAsync(int departmentId, Stream fileStream, string fileName);

        /// <summary>
        /// Save a user profile photo
        /// </summary>
        Task<string> SaveUserPhotoAsync(string username, Stream fileStream, string fileName);

        /// <summary>
        /// Delete a file
        /// </summary>
        Task<bool> DeleteFileAsync(string relativePath);

        /// <summary>
        /// Get the full physical path for a relative web path
        /// </summary>
        string GetPhysicalPath(string relativePath);
    }

    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FileStorageService> _logger;
        private const string ASSETS_FOLDER = "assets";
        private const string EMPLOYEES_FOLDER = "employees";
        private const string DEPARTMENTS_FOLDER = "departments";
        private const string USERS_FOLDER = "users";
        private const int MAX_FILE_SIZE = 5 * 1024 * 1024; // 5MB

        public FileStorageService(IWebHostEnvironment environment, ILogger<FileStorageService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string> SaveEmployeePhotoAsync(int employeeId, Stream fileStream, string fileName)
        {
            try
            {
                if (fileStream.Length > MAX_FILE_SIZE)
                    throw new ArgumentException("File size exceeds 5MB limit");

                // Create directory structure: wwwroot/assets/employees/[employeeId]/
                var employeeFolder = Path.Combine(_environment.WebRootPath, ASSETS_FOLDER, EMPLOYEES_FOLDER, employeeId.ToString());
                Directory.CreateDirectory(employeeFolder);

                // Generate unique filename with timestamp
                var fileExtension = Path.GetExtension(fileName);
                var timestamp = DateTime.UtcNow.Ticks;
                var uniqueFileName = $"{employeeId}_{timestamp}{fileExtension}";
                var filePath = Path.Combine(employeeFolder, uniqueFileName);

                // Save file
                using (var fileStream_Write = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    await fileStream.CopyToAsync(fileStream_Write);
                }

                // Return relative web path
                var relativePath = $"/assets/{EMPLOYEES_FOLDER}/{employeeId}/{uniqueFileName}";
                _logger.LogInformation($"Employee photo saved: {relativePath}");
                return relativePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error saving employee photo for employee {employeeId}");
                throw;
            }
        }

        public async Task<string> SaveDepartmentLogoAsync(int departmentId, Stream fileStream, string fileName)
        {
            try
            {
                if (fileStream.Length > MAX_FILE_SIZE)
                    throw new ArgumentException("File size exceeds 5MB limit");

                // Create directory structure: wwwroot/assets/departments/[departmentId]/
                var departmentFolder = Path.Combine(_environment.WebRootPath, ASSETS_FOLDER, DEPARTMENTS_FOLDER, departmentId.ToString());
                Directory.CreateDirectory(departmentFolder);

                // Generate unique filename with timestamp
                var fileExtension = Path.GetExtension(fileName);
                var timestamp = DateTime.UtcNow.Ticks;
                var uniqueFileName = $"{departmentId}_{timestamp}{fileExtension}";
                var filePath = Path.Combine(departmentFolder, uniqueFileName);

                // Save file
                using (var fileStream_Write = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    await fileStream.CopyToAsync(fileStream_Write);
                }

                // Return relative web path
                var relativePath = $"/assets/{DEPARTMENTS_FOLDER}/{departmentId}/{uniqueFileName}";
                _logger.LogInformation($"Department logo saved: {relativePath}");
                return relativePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error saving department logo for department {departmentId}");
                throw;
            }
        }

        public async Task<string> SaveUserPhotoAsync(string username, Stream fileStream, string fileName)
        {
            try
            {
                if (fileStream.Length > MAX_FILE_SIZE)
                    throw new ArgumentException("File size exceeds 5MB limit");

                if (string.IsNullOrEmpty(username))
                    throw new ArgumentException("Username is required");

                // Create directory structure: wwwroot/assets/users/[username]/
                var userFolder = Path.Combine(_environment.WebRootPath, ASSETS_FOLDER, USERS_FOLDER, username);
                Directory.CreateDirectory(userFolder);

                // Delete old photos from this user's folder
                try
                {
                    var oldFiles = Directory.GetFiles(userFolder);
                    foreach (var oldFile in oldFiles)
                    {
                        System.IO.File.Delete(oldFile);
                        _logger.LogInformation($"Deleted old user photo: {oldFile}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Could not delete old photos for user {username}");
                }

                // Generate filename with timestamp
                var fileExtension = Path.GetExtension(fileName);
                var timestamp = DateTime.UtcNow.Ticks;
                var uniqueFileName = $"{username}_{timestamp}{fileExtension}";
                var filePath = Path.Combine(userFolder, uniqueFileName);

                // Save file
                using (var fileStream_Write = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    await fileStream.CopyToAsync(fileStream_Write);
                }

                // Return relative web path
                var relativePath = $"/assets/{USERS_FOLDER}/{username}/{uniqueFileName}";
                _logger.LogInformation($"User photo saved: {relativePath}");
                return relativePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error saving user photo for user {username}");
                throw;
            }
        }

        public Task<bool> DeleteFileAsync(string relativePath)
        {
            try
            {
                if (string.IsNullOrEmpty(relativePath))
                    return Task.FromResult(false);

                var filePath = GetPhysicalPath(relativePath);
                if (!System.IO.File.Exists(filePath))
                    return Task.FromResult(false);

                System.IO.File.Delete(filePath);
                _logger.LogInformation($"File deleted: {relativePath}");
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting file: {relativePath}");
                return Task.FromResult(false);
            }
        }

        public string GetPhysicalPath(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return string.Empty;

            var normalizedPath = relativePath.TrimStart('/').Replace("/", "\\");
            return Path.Combine(_environment.WebRootPath, normalizedPath);
        }
    }
}
