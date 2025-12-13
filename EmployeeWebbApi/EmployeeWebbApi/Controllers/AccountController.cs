using EmployeeWebbApi.DTO;
using EmployeeWebbApi.Authorization;
using EmployeeWebbApi.Services;
using MesClasses.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using System.ComponentModel.DataAnnotations;

namespace EmployeeWebbApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AccountController> _logger;
        private readonly IEmailService _emailService;
        private readonly IAuditLogService _auditLogService;
        private readonly IFileStorageService _fileStorageService;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            ILogger<AccountController> logger,
            IEmailService emailService,
            IAuditLogService auditLogService,
            IFileStorageService fileStorageService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _logger = logger;
            _emailService = emailService;
            _auditLogService = auditLogService;
            _fileStorageService = fileStorageService;
        }

        #region Authentication Endpoints

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            if (registerDTO == null)
            {
                return BadRequest(new { message = "Registration data is required." });
            }

            // Validation
            if (string.IsNullOrWhiteSpace(registerDTO.Username))
            {
                ModelState.AddModelError("username", "Username is required.");
            }
            else if (registerDTO.Username.Length < 3)
            {
                ModelState.AddModelError("username", "Username must be at least 3 characters.");
            }

            if (string.IsNullOrWhiteSpace(registerDTO.Email))
            {
                ModelState.AddModelError("email", "Email is required.");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(registerDTO.Email, 
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                ModelState.AddModelError("email", "Invalid email format.");
            }

            if (string.IsNullOrWhiteSpace(registerDTO.Password))
            {
                ModelState.AddModelError("password", "Password is required.");
            }
            else if (registerDTO.Password.Length < 4)
            {
                ModelState.AddModelError("password", "Password must be at least 4 characters long.");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
                    );
                return BadRequest(new 
                { 
                    message = "Validation failed",
                    code = "VALIDATION_ERROR",
                    errors = errors
                });
            }

            // Check for existing user
            var existingUser = await _userManager.FindByNameAsync(registerDTO.Username);
            if (existingUser != null)
            {
                return Conflict(new { message = "Username already exists!", code = "USERNAME_EXISTS" });
            }

            var existingEmail = await _userManager.FindByEmailAsync(registerDTO.Email);
            if (existingEmail != null)
            {
                return Conflict(new { message = "Email already registered!", code = "EMAIL_EXISTS" });
            }

            // Generate activation token
            var activationToken = GenerateSecureToken();
            var activationTokenExpiry = DateTime.UtcNow.AddHours(24);

            // Create user - NOT active, NOT approved by default
            var applicationUser = new ApplicationUser
            {
                UserName = registerDTO.Username,
                Email = registerDTO.Email,
                IsActive = false,
                IsApproved = false,
                ActivationToken = activationToken,
                ActivationTokenExpiry = activationTokenExpiry,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(applicationUser, registerDTO.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return BadRequest(new { message = "Registration failed.", errors = errors });
            }

            // Assign default "Employee" role
            await EnsureRoleExists(Roles.Employee);
            await _userManager.AddToRoleAsync(applicationUser, Roles.Employee);

            // Send activation email
            try
            {
                await _emailService.SendActivationEmailAsync(registerDTO.Email, registerDTO.Username, activationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send activation email to {Email}", registerDTO.Email);
            }

            // Log the registration
            await _auditLogService.LogAsync(
                applicationUser.Id, 
                registerDTO.Username, 
                AuditActions.UserRegistered, 
                "User", 
                applicationUser.Id,
                $"Email: {registerDTO.Email}",
                GetClientIpAddress()
            );

            _logger.LogInformation("User {Username} registered. Awaiting email activation and admin approval.", registerDTO.Username);

            return StatusCode(201, new 
            { 
                message = "Registration successful. Please check your email to activate your account. Your account will also require admin approval before you can log in.",
                userId = applicationUser.Id,
                requiresActivation = true,
                requiresApproval = true
            });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            if (string.IsNullOrWhiteSpace(loginDTO.Username) || string.IsNullOrWhiteSpace(loginDTO.Password))
            {
                return BadRequest(new { message = "Username and password are required." });
            }

            var user = await _userManager.FindByNameAsync(loginDTO.Username);

            if (user == null)
            {
                _logger.LogWarning("Login attempt failed: User {Username} not found", loginDTO.Username);
                return Unauthorized(new { message = "Invalid username or password", code = "INVALID_CREDENTIALS" });
            }

            // Check if email is activated
            if (!user.IsActive)
            {
                _logger.LogWarning("Login attempt for inactive user {Username}", loginDTO.Username);
                return Unauthorized(new 
                { 
                    message = "Please activate your account via the email link before logging in.",
                    code = "NOT_ACTIVATED"
                });
            }

            // Check if admin has approved
            if (!user.IsApproved)
            {
                _logger.LogWarning("Login attempt for unapproved user {Username}", loginDTO.Username);
                return Unauthorized(new 
                { 
                    message = "Your account is awaiting admin approval.",
                    code = "NOT_APPROVED"
                });
            }

            // Check if account is locked out
            if (await _userManager.IsLockedOutAsync(user))
            {
                _logger.LogWarning("Login attempt for locked out user {Username}", loginDTO.Username);
                return Unauthorized(new 
                { 
                    message = "Account is temporarily locked due to multiple failed login attempts. Please try again later.",
                    code = "ACCOUNT_LOCKED"
                });
            }

            if (!await _userManager.CheckPasswordAsync(user, loginDTO.Password))
            {
                // Record failed attempt
                await _userManager.AccessFailedAsync(user);
                
                var failCount = await _userManager.GetAccessFailedCountAsync(user);
                _logger.LogWarning("Login attempt failed: Invalid password for user {Username}. Failed attempts: {FailCount}", 
                    loginDTO.Username, failCount);
                
                if (await _userManager.IsLockedOutAsync(user))
                {
                    return Unauthorized(new 
                    { 
                        message = "Account locked due to multiple failed login attempts. Please try again in 15 minutes.",
                        code = "ACCOUNT_LOCKED"
                    });
                }
                
                return Unauthorized(new { message = "Invalid username or password", code = "INVALID_CREDENTIALS" });
            }

            // Reset failed access count on successful login
            await _userManager.ResetAccessFailedCountAsync(user);

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            // Log login
            await _auditLogService.LogAsync(
                user.Id,
                user.UserName ?? string.Empty,
                AuditActions.UserLogin,
                "User",
                user.Id,
                null,
                GetClientIpAddress()
            );

            // Get user roles
            var userRoles = await _userManager.GetRolesAsync(user);
            var rolesList = userRoles.ToList();

            // Build claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.Id)
            };

            // Add role claims
            foreach (var role in rolesList)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Add permission claims based on roles
            var allPermissions = new List<string>();
            foreach (var role in rolesList)
            {
                var permissions = RolePermissionMapping.GetPermissionsForRole(role);
                allPermissions.AddRange(permissions);
            }

            // Add unique permissions as claims
            var uniquePermissions = allPermissions.Distinct().ToList();
            foreach (var permission in uniquePermissions)
            {
                claims.Add(new Claim("Permission", permission));
            }

            // Generate JWT token
            var secretKey = _configuration["JWT:SecretKey"] 
                ?? throw new InvalidOperationException("JWT:SecretKey not configured");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenExpiration = _configuration.GetValue<int>("JWT:ExpirationMinutes", 60);
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(tokenExpiration),
                signingCredentials: creds,
                notBefore: DateTime.UtcNow
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            _logger.LogInformation("User {Username} logged in successfully with roles: {Roles}", 
                loginDTO.Username, string.Join(", ", rolesList));

            return Ok(new LoginResponseDTO
            {
                Token = tokenString,
                Expiration = token.ValidTo,
                Username = loginDTO.Username,
                UserId = user.Id,
                Roles = rolesList,
                Permissions = uniquePermissions
            });
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            var username = User.Identity?.Name;
            _logger.LogInformation("User {Username} logged out", username);
            
            return Ok(new { message = "Logged out successfully" });
        }

        [HttpGet("verify")]
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> VerifyToken()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || !user.IsActive)
            {
                return Unauthorized(new { message = "User not found or inactive" });
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var rolesList = userRoles.ToList();

            // Get permissions for all user roles
            var allPermissions = new List<string>();
            foreach (var role in rolesList)
            {
                var permissions = RolePermissionMapping.GetPermissionsForRole(role);
                allPermissions.AddRange(permissions);
            }
            var uniquePermissions = allPermissions.Distinct().ToList();

            return Ok(new 
            {
                userId = user.Id,
                username = user.UserName,
                email = user.Email,
                roles = rolesList,
                permissions = uniquePermissions,
                isActive = user.IsActive
            });
        }

        [HttpPost("refresh-token")]
        [Authorize]
        public async Task<IActionResult> RefreshToken()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || !user.IsActive)
            {
                return Unauthorized(new { message = "User not found or inactive" });
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var rolesList = userRoles.ToList();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in rolesList)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var secretKey = _configuration["JWT:SecretKey"]!;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenExpiration = _configuration.GetValue<int>("JWT:ExpirationMinutes", 60);
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(tokenExpiration),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { token = tokenString, expiration = token.ValidTo });
        }

        [HttpGet("activate")]
        [AllowAnonymous]
        public async Task<IActionResult> ActivateAccount([FromQuery] string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return BadRequest(new { message = "Activation token is required.", code = "MISSING_TOKEN" });
            }

            var user = _userManager.Users.FirstOrDefault(u => u.ActivationToken == token);

            if (user == null)
            {
                return BadRequest(new { message = "Invalid activation token.", code = "INVALID_TOKEN" });
            }

            if (user.ActivationTokenExpiry == null || user.ActivationTokenExpiry < DateTime.UtcNow)
            {
                return BadRequest(new { message = "Activation token has expired. Please request a new one.", code = "TOKEN_EXPIRED" });
            }

            if (user.IsActive)
            {
                return Ok(new 
                { 
                    message = "Your account is already activated. " + (user.IsApproved ? "You can now log in." : "Awaiting admin approval."),
                    alreadyActivated = true,
                    isApproved = user.IsApproved
                });
            }

            user.IsActive = true;
            user.ActivationToken = null;
            user.ActivationTokenExpiry = null;
            
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Failed to activate account.", errors = result.Errors });
            }

            // Log activation
            await _auditLogService.LogAsync(
                user.Id,
                user.UserName ?? string.Empty,
                AuditActions.UserActivated,
                "User",
                user.Id,
                null,
                GetClientIpAddress()
            );

            _logger.LogInformation("User {Username} activated their account", user.UserName);

            var responseMessage = user.IsApproved 
                ? "Your account has been activated successfully! You can now log in."
                : "Your account has been activated successfully! Your account is now awaiting admin approval before you can log in.";

            return Ok(new 
            { 
                message = responseMessage,
                activated = true,
                isApproved = user.IsApproved
            });
        }

        [HttpPost("request-activation-resend")]
        [AllowAnonymous]
        public async Task<IActionResult> ResendActivationEmail([FromBody] ResendActivationDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest(new { message = "Email is required." });
            }

            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                // Don't reveal if email exists
                return Ok(new { message = "If the email exists, an activation link has been sent." });
            }

            if (user.IsActive)
            {
                return Ok(new { message = "This account is already activated." });
            }

            // Generate new activation token
            var activationToken = GenerateSecureToken();
            var activationTokenExpiry = DateTime.UtcNow.AddHours(24);

            user.ActivationToken = activationToken;
            user.ActivationTokenExpiry = activationTokenExpiry;

            await _userManager.UpdateAsync(user);

            // Send activation email
            try
            {
                await _emailService.SendActivationEmailAsync(user.Email!, user.UserName!, activationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to resend activation email to {Email}", dto.Email);
            }

            _logger.LogInformation("Activation email resent to {Email}", dto.Email);

            return Ok(new { message = "If the email exists, an activation link has been sent." });
        }

        #endregion

        #region Admin Approval Endpoints

        [HttpGet("admin/pending-users")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetPendingUsers()
        {
            var pendingUsers = _userManager.Users
                .Where(u => !u.IsApproved || !u.IsActive)
                .ToList();

            var userDTOs = new List<object>();
            foreach (var user in pendingUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userDTOs.Add(new
                {
                    id = user.Id,
                    username = user.UserName,
                    email = user.Email,
                    roles = roles.ToList(),
                    isActive = user.IsActive,
                    isApproved = user.IsApproved,
                    createdAt = user.CreatedAt
                });
            }

            return Ok(new { pendingUsers = userDTOs, count = userDTOs.Count });
        }

        [HttpPost("admin/approve-user")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> ApproveUser([FromBody] ApproveUserDTO dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId);

            if (user == null)
            {
                return NotFound(new { message = "User not found.", code = "USER_NOT_FOUND" });
            }

            if (user.IsApproved)
            {
                return Ok(new { message = "User is already approved." });
            }

            if (!user.IsActive)
            {
                return BadRequest(new { message = "User must activate their email before approval.", code = "NOT_ACTIVATED" });
            }

            user.IsApproved = true;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Failed to approve user.", errors = result.Errors });
            }

            // Get admin info
            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
            var adminUsername = User.FindFirst(ClaimTypes.Name)?.Value ?? "Admin";

            // Log approval
            await _auditLogService.LogAsync(
                adminId,
                adminUsername,
                AuditActions.UserApproved,
                "User",
                user.Id,
                $"Approved user: {user.UserName}",
                GetClientIpAddress()
            );

            // Send approval email
            try
            {
                await _emailService.SendApprovalEmailAsync(user.Email!, user.UserName!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send approval email to {Email}", user.Email);
            }

            _logger.LogInformation("Admin {AdminUsername} approved user {Username}", adminUsername, user.UserName);

            return Ok(new { message = "User approved successfully.", userId = user.Id });
        }

        [HttpPost("admin/reject-user")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> RejectUser([FromBody] RejectUserDTO dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId);

            if (user == null)
            {
                return NotFound(new { message = "User not found.", code = "USER_NOT_FOUND" });
            }

            // Get admin info
            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";
            var adminUsername = User.FindFirst(ClaimTypes.Name)?.Value ?? "Admin";

            // Log rejection
            await _auditLogService.LogAsync(
                adminId,
                adminUsername,
                AuditActions.UserRejected,
                "User",
                user.Id,
                $"Rejected user: {user.UserName}, Reason: {dto.Reason}",
                GetClientIpAddress()
            );

            // Send rejection email
            try
            {
                await _emailService.SendRejectionEmailAsync(user.Email!, user.UserName!, dto.Reason);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send rejection email to {Email}", user.Email);
            }

            // Optionally delete the user or just mark as rejected
            if (dto.DeleteUser)
            {
                await _userManager.DeleteAsync(user);
                _logger.LogInformation("Admin {AdminUsername} rejected and deleted user {Username}", adminUsername, user.UserName);
            }
            else
            {
                user.IsApproved = false;
                user.IsActive = false;
                await _userManager.UpdateAsync(user);
                _logger.LogInformation("Admin {AdminUsername} rejected user {Username}", adminUsername, user.UserName);
            }

            return Ok(new { message = "User rejected successfully." });
        }

        #endregion

        #region User Management Endpoints (Admin Only)

        [HttpGet("users")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = _userManager.Users.ToList();
            var userDTOs = new List<UserDTO>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userDTOs.Add(new UserDTO
                {
                    Id = user.Id,
                    Username = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    Roles = roles.ToList(),
                    CreatedAt = user.CreatedAt,
                    IsActive = user.IsActive,
                    IsApproved = user.IsApproved
                });
            }

            return Ok(userDTOs);
        }

        [HttpGet("users/{id}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetUserById(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userDTO = new UserDTO
            {
                Id = user.Id,
                Username = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList(),
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                IsApproved = user.IsApproved
            };

            return Ok(userDTO);
        }

        [HttpGet("users/username/{username}")]
        [Authorize]
        public async Task<IActionResult> GetUserByUsername(string username)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUsername = User.FindFirst(ClaimTypes.Name)?.Value;
            var isAdmin = User.IsInRole(Roles.Admin);

            // SECURITY: Users can only view their own profile unless they're admin
            if (!isAdmin && currentUsername != username)
            {
                return StatusCode(403, new { message = "You can only view your own profile", code = "ACCESS_DENIED" });
            }

            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userDTO = new UserDTO
            {
                Id = user.Id,
                Username = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList(),
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                IsApproved = user.IsApproved
            };

            return Ok(userDTO);
        }

        [HttpPut("users/username/{username}/profile")]
        [Authorize]
        public async Task<IActionResult> UpdateUserProfile(string username, [FromBody] UpdateUserProfileDTO dto)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUsername = User.FindFirst(ClaimTypes.Name)?.Value;
            var isAdmin = User.IsInRole(Roles.Admin);

            // SECURITY: Users can only update their own profile unless they're admin
            if (!isAdmin && currentUsername != username)
            {
                return StatusCode(403, new { message = "You can only update your own profile", code = "ACCESS_DENIED" });
            }

            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
            {
                return NotFound(new { message = "User not found", code = "USER_NOT_FOUND" });
            }

            // Update email if provided and different
            if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != user.Email)
            {
                // Check if email is already in use
                var existingUser = await _userManager.FindByEmailAsync(dto.Email);
                if (existingUser != null && existingUser.Id != user.Id)
                {
                    return BadRequest(new { message = "Email is already in use", code = "EMAIL_EXISTS" });
                }

                user.Email = dto.Email;
                user.NormalizedEmail = _userManager.NormalizeEmail(dto.Email);
            }

            // Update FullName if provided
            if (!string.IsNullOrWhiteSpace(dto.FullName))
            {
                user.FullName = dto.FullName;
            }

            // Update PhotoUrl if provided
            if (dto.PhotoUrl != null)
            {
                user.PhotoUrl = dto.PhotoUrl;
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Failed to update profile", errors = result.Errors, code = "UPDATE_FAILED" });
            }

            // Log profile update
            await _auditLogService.LogAsync(
                currentUserId ?? "system",
                currentUsername ?? "Unknown",
                AuditActions.UserProfileUpdated,
                "User",
                user.Id,
                $"Updated profile for user: {username}",
                GetClientIpAddress()
            );

            _logger.LogInformation("User {Username} updated their profile", username);

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new UserDTO
            {
                Id = user.Id,
                Username = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList(),
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                IsApproved = user.IsApproved
            });
        }

        [HttpPost("users")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> CreateUser(CreateUserDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingUser = await _userManager.FindByNameAsync(dto.Username);
            if (existingUser != null)
            {
                return BadRequest(new { message = "Username already exists" });
            }

            var user = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email,
                IsActive = true,
                IsApproved = true, // Admin-created users are pre-approved
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = "User creation failed", errors = result.Errors });
            }

            await EnsureRoleExists(dto.Role);
            await _userManager.AddToRoleAsync(user, dto.Role);

            _logger.LogInformation("Admin created user {Username} with role {Role}", dto.Username, dto.Role);

            return Ok(new { message = "User created successfully", userId = user.Id });
        }

        [HttpPut("users/{id}/role")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> ChangeUserRole(string id, [FromBody] ChangeRoleDTO dto)
        {
            if (id != dto.UserId)
            {
                return BadRequest(new { message = "User ID mismatch" });
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            if (!Roles.All.Contains(dto.Role))
            {
                return BadRequest(new { message = $"Invalid role. Valid roles: {string.Join(", ", Roles.All)}" });
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            await EnsureRoleExists(dto.Role);
            var result = await _userManager.AddToRoleAsync(user, dto.Role);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Failed to change role", errors = result.Errors });
            }

            // Get admin info
            var adminUsername = User.FindFirst(ClaimTypes.Name)?.Value ?? "Admin";
            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";

            // Log role change
            await _auditLogService.LogAsync(
                adminId,
                adminUsername,
                AuditActions.RoleAssigned,
                "User",
                user.Id,
                $"Changed role from {string.Join(", ", currentRoles)} to {dto.Role}",
                GetClientIpAddress()
            );

            // Send role change email
            try
            {
                await _emailService.SendRoleChangeEmailAsync(user.Email!, user.UserName!, dto.Role, adminUsername);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send role change email to {Email}", user.Email);
            }

            _logger.LogInformation("User {Username} role changed to {Role} by admin {AdminUsername}", user.UserName, dto.Role, adminUsername);

            return Ok(new { message = "Role updated successfully", newRole = dto.Role });
        }

        [HttpPut("users/{id}/password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(string id, [FromBody] ChangePasswordDTO dto)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var isAdmin = User.IsInRole(Roles.Admin);

            if (id != currentUserId && !isAdmin)
            {
                return Forbid();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Password change failed", errors = result.Errors });
            }

            _logger.LogInformation("User {Username} changed password", user.UserName);

            return Ok(new { message = "Password changed successfully" });
        }

        [HttpDelete("users/{id}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (id == currentUserId)
            {
                return BadRequest(new { message = "Cannot delete your own account" });
            }

            var username = user.UserName;
            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = "User deletion failed", errors = result.Errors });
            }

            // Log deletion
            var adminUsername = User.FindFirst(ClaimTypes.Name)?.Value ?? "Admin";
            await _auditLogService.LogAsync(
                currentUserId ?? "system",
                adminUsername,
                AuditActions.UserDeleted,
                "User",
                id,
                $"Deleted user: {username}",
                GetClientIpAddress()
            );

            _logger.LogInformation("Admin {AdminUsername} deleted user {Username}", adminUsername, username);

            return Ok(new { message = "User deleted successfully" });
        }

        [HttpPut("users/{id}/toggle-status")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> ToggleUserStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            var wasActive = user.IsActive;
            user.IsActive = !user.IsActive;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Failed to update user status" });
            }

            // Get admin info
            var adminUsername = User.FindFirst(ClaimTypes.Name)?.Value ?? "Admin";
            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";

            // Log status change
            await _auditLogService.LogAsync(
                adminId,
                adminUsername,
                user.IsActive ? AuditActions.UserActivated : "UserDeactivated",
                "User",
                user.Id,
                $"User {user.UserName} {(user.IsActive ? "activated" : "deactivated")} by {adminUsername}",
                GetClientIpAddress()
            );

            // Send email notification
            try
            {
                if (user.IsActive)
                {
                    await _emailService.SendAccountActivatedEmailAsync(user.Email!, user.UserName!, adminUsername);
                }
                else
                {
                    await _emailService.SendAccountDeactivatedEmailAsync(user.Email!, user.UserName!, adminUsername, null);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send status change email to {Email}", user.Email);
            }

            _logger.LogInformation("User {Username} status changed to {Status} by {AdminUsername}", 
                user.UserName, user.IsActive ? "Active" : "Inactive", adminUsername);

            return Ok(new { message = "User status updated successfully", isActive = user.IsActive });
        }

        #endregion

        #region Role Management Endpoints

        [HttpGet("roles")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = new List<object>();
            
            foreach (var roleName in Roles.All)
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(roleName);
                roles.Add(new 
                { 
                    name = roleName,
                    userCount = usersInRole.Count
                });
            }
            
            return Ok(roles);
        }

        [HttpGet("roles/{roleName}/permissions")]
        [Authorize(Roles = Roles.Admin)]
        public IActionResult GetRolePermissions(string roleName)
        {
            if (!Roles.All.Contains(roleName))
            {
                return NotFound(new { message = "Role not found" });
            }

            var permissions = RolePermissionMapping.GetPermissionsForRole(roleName);
            return Ok(new { role = roleName, permissions });
        }

        #endregion

        #region Password Reset

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid request", code = "INVALID_REQUEST" });

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                // Don't reveal that user doesn't exist - security best practice
                return Ok(new { message = "If the email exists, a password reset link has been sent", code = "RESET_EMAIL_SENT" });
            }

            // Generate reset token
            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            
            // Store token expiry (24 hours)
            user.PasswordResetToken = resetToken;
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(24);
            await _userManager.UpdateAsync(user);

            // Send reset email
            try
            {
                await _emailService.SendPasswordResetEmailAsync(user.Email!, user.UserName!, resetToken);
                
                _logger.LogInformation("Password reset email sent to {Email}", user.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send password reset email to {Email}", user.Email);
                // Don't expose email sending failures to user
            }

            return Ok(new { message = "If the email exists, a password reset link has been sent", code = "RESET_EMAIL_SENT" });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Invalid request", code = "INVALID_REQUEST" });

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return BadRequest(new { message = "Invalid reset request", code = "INVALID_RESET" });
            }

            // Verify token hasn't expired
            if (user.PasswordResetTokenExpiry == null || user.PasswordResetTokenExpiry < DateTime.UtcNow)
            {
                return BadRequest(new { message = "Reset token has expired. Please request a new one", code = "TOKEN_EXPIRED" });
            }

            // Verify token matches
            if (user.PasswordResetToken != dto.Token)
            {
                return BadRequest(new { message = "Invalid reset token", code = "INVALID_TOKEN" });
            }

            // Reset password
            var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return BadRequest(new { message = "Password reset failed", code = "RESET_FAILED", errors });
            }

            // Clear reset token
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Password successfully reset for user {Email}", user.Email);

            return Ok(new { message = "Password reset successfully", code = "RESET_SUCCESS" });
        }

        #endregion

        #region Helper Methods

        private async Task EnsureRoleExists(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        private string GenerateSecureToken()
        {
            var randomBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            return Convert.ToBase64String(randomBytes).Replace("+", "-").Replace("/", "_").Replace("=", "");
        }

        private string GetClientIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }

        #endregion

        #region Diagnostic Endpoints

        [HttpGet("debug/claims")]
        [Authorize(Roles = Roles.Admin)]
        public IActionResult GetClaimsDebug()
        {
            // SECURITY: Only available to admins in development
            var environment = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
            if (!environment.IsDevelopment())
            {
                return NotFound();
            }

            var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
            var roles = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
            var permissions = User.Claims.Where(c => c.Type == "Permission").Select(c => c.Value).ToList();
            
            return Ok(new
            {
                allClaims = claims,
                roles = roles,
                permissions = permissions,
                username = User.Identity?.Name,
                isAuthenticated = User.Identity?.IsAuthenticated ?? false
            });
        }

        [HttpPost("users/{username}/upload-photo")]
        [Authorize]
        [RequestSizeLimit(5 * 1024 * 1024)] // 5MB limit
        public async Task<IActionResult> UploadUserPhoto(string username, [FromForm] IFormFile photo)
        {
            try
            {
                var currentUsername = User.FindFirst(ClaimTypes.Name)?.Value;
                var isAdmin = User.IsInRole(Roles.Admin);

                // SECURITY: Users can only upload their own photo unless they're admin
                if (!isAdmin && currentUsername != username)
                {
                    return StatusCode(403, new { message = "You can only upload your own photo", code = "ACCESS_DENIED" });
                }

                if (photo == null || photo.Length == 0)
                    return BadRequest(new { message = "No photo uploaded" });

                // Validate file type
                var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp" };
                if (!allowedTypes.Contains(photo.ContentType.ToLower()))
                    return BadRequest(new { message = "Only JPG, PNG, GIF, and WebP images are allowed" });

                // Validate file size (5MB)
                if (photo.Length > 5 * 1024 * 1024)
                    return BadRequest(new { message = "File size exceeds 5MB limit" });

                // Get user
                var user = await _userManager.FindByNameAsync(username);
                if (user == null)
                    return NotFound(new { message = "User not found", code = "USER_NOT_FOUND" });

                // Delete old photo if exists
                if (!string.IsNullOrEmpty(user.PhotoUrl))
                {
                    await _fileStorageService.DeleteFileAsync(user.PhotoUrl);
                }

                // Save new photo using FileStorageService
                using (var stream = photo.OpenReadStream())
                {
                    var photoPath = await _fileStorageService.SaveUserPhotoAsync(username, stream, photo.FileName);
                    
                    // Update user photo URL
                    user.PhotoUrl = photoPath;
                    var result = await _userManager.UpdateAsync(user);
                    
                    if (!result.Succeeded)
                    {
                        return BadRequest(new { message = "Failed to update profile photo", code = "UPDATE_FAILED" });
                    }

                    _logger.LogInformation("User {Username} uploaded new profile photo", username);
                    return Ok(new { photoUrl = user.PhotoUrl });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading photo for user {Username}", username);
                return StatusCode(500, new { message = "An error occurred while uploading the photo", code = "UPLOAD_ERROR" });
            }
        }

        #endregion
    }
}
