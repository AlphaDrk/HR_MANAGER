using System.Net;
using System.Net.Mail;

namespace EmployeeWebbApi.Services
{
    public interface IEmailService
    {
        Task SendActivationEmailAsync(string email, string username, string activationToken);
        Task SendApprovalEmailAsync(string email, string username);
        Task SendRejectionEmailAsync(string email, string username, string? reason);
        Task SendRoleChangeEmailAsync(string email, string username, string newRole, string changedBy);
        Task SendPasswordResetEmailAsync(string email, string username, string resetToken);
        Task SendAccountActivatedEmailAsync(string email, string username, string activatedBy);
        Task SendAccountDeactivatedEmailAsync(string email, string username, string deactivatedBy, string? reason);
        Task SendContractEmailAsync(string email, string employeeName, int contractId, string contractType, decimal salary, DateTime startDate, DateTime? endDate);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        private readonly string _frontendUrl;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _frontendUrl = _configuration["FrontendUrl"] ?? "http://localhost:5173";
        }

        public async Task SendActivationEmailAsync(string email, string username, string activationToken)
        {
            var activationUrl = $"{_frontendUrl}/activate?token={activationToken}";
            
            var subject = "Activate Your Account - HR Management System";
            var body = EmailTemplates.GetActivationEmailTemplate(username, activationUrl);

            await SendEmailAsync(email, subject, body);
            _logger.LogInformation("Activation email sent to {Email}", email);
        }

        public async Task SendApprovalEmailAsync(string email, string username)
        {
            var loginUrl = $"{_frontendUrl}/login";
            
            var subject = "Your Account Has Been Approved - HR Management System";
            var body = EmailTemplates.GetApprovalEmailTemplate(username, loginUrl);

            await SendEmailAsync(email, subject, body);
            _logger.LogInformation("Approval email sent to {Email}", email);
        }

        public async Task SendRejectionEmailAsync(string email, string username, string? reason)
        {
            var subject = "Account Registration Update - HR Management System";
            var body = EmailTemplates.GetRejectionEmailTemplate(username, reason);

            await SendEmailAsync(email, subject, body);
            _logger.LogInformation("Rejection email sent to {Email}", email);
        }

        public async Task SendRoleChangeEmailAsync(string email, string username, string newRole, string changedBy)
        {
            var subject = "Your Role Has Been Updated - HR Management System";
            var body = EmailTemplates.GetRoleChangeEmailTemplate(username, newRole, changedBy);

            await SendEmailAsync(email, subject, body);
            _logger.LogInformation("Role change email sent to {Email}", email);
        }

        public async Task SendPasswordResetEmailAsync(string email, string username, string resetToken)
        {
            var resetUrl = $"{_frontendUrl}/reset-password?token={resetToken}";
            
            var subject = "Password Reset Request - HR Management System";
            var body = EmailTemplates.GetPasswordResetEmailTemplate(username, resetUrl);

            await SendEmailAsync(email, subject, body);
            _logger.LogInformation("Password reset email sent to {Email}", email);
        }

        public async Task SendAccountActivatedEmailAsync(string email, string username, string activatedBy)
        {
            var loginUrl = $"{_frontendUrl}/login";
            
            var subject = "Your Account Has Been Activated - HR Management System";
            var body = EmailTemplates.GetAccountActivatedEmailTemplate(username, activatedBy, loginUrl);

            await SendEmailAsync(email, subject, body);
            _logger.LogInformation("Account activated email sent to {Email}", email);
        }

        public async Task SendAccountDeactivatedEmailAsync(string email, string username, string deactivatedBy, string? reason)
        {
            var subject = "Your Account Has Been Deactivated - HR Management System";
            var body = EmailTemplates.GetAccountDeactivatedEmailTemplate(username, deactivatedBy, reason);

            await SendEmailAsync(email, subject, body);
            _logger.LogInformation("Account deactivated email sent to {Email}", email);
        }

        public async Task SendContractEmailAsync(string email, string employeeName, int contractId, string contractType, decimal salary, DateTime startDate, DateTime? endDate)
        {
            var subject = $"Your Contract #{contractId} - HR Management System";
            var body = EmailTemplates.GetContractEmailTemplate(employeeName, contractId, contractType, salary, startDate, endDate);

            await SendEmailAsync(email, subject, body);
            _logger.LogInformation("Contract email sent to {Email} for contract {ContractId}", email, contractId);
        }

        private async Task SendEmailAsync(string to, string subject, string body)
        {
            var emailEnabled = _configuration.GetValue<bool>("Email:Enabled", false);
            
            if (!emailEnabled)
            {
                _logger.LogWarning("Email sending is disabled. Email would have been sent to {To} with subject: {Subject}", to, subject);
                _logger.LogDebug("Email body: {Body}", body);
                return;
            }

            try
            {
                using var smtpClient = new SmtpClient(_configuration["Email:SmtpHost"])
                {
                    Port = _configuration.GetValue<int>("Email:SmtpPort", 587),
                    Credentials = new NetworkCredential(
                        _configuration["Email:Username"],
                        _configuration["Email:Password"]
                    ),
                    EnableSsl = _configuration.GetValue<bool>("Email:EnableSsl", true),
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_configuration["Email:FromAddress"]!, _configuration["Email:FromName"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(to);

                await smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation("Email sent successfully to {To}", to);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}. Error: {Error}", to, ex.Message);
                throw;
            }
        }
    }

    public static class EmailTemplates
    {
        public static string GetActivationEmailTemplate(string username, string activationUrl)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #4F46E5; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f9f9f9; padding: 30px; }}
        .button {{ display: inline-block; padding: 12px 30px; background-color: #4F46E5; color: white; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Welcome to HR Management System</h1>
        </div>
        <div class=""content"">
            <h2>Hello {username},</h2>
            <p>Thank you for registering with our HR Management System!</p>
            <p>To activate your account and complete the registration process, please click the button below:</p>
            <p style=""text-align: center;"">
                <a href=""{activationUrl}"" class=""button"">Activate My Account</a>
            </p>
            <p>Or copy and paste this link into your browser:</p>
            <p style=""word-break: break-all; color: #4F46E5;"">{activationUrl}</p>
            <p><strong>Important:</strong> After activating your email, your account will need to be approved by an administrator before you can log in.</p>
            <p>This activation link will expire in 24 hours.</p>
            <p>If you did not create an account, please ignore this email.</p>
        </div>
        <div class=""footer"">
            <p>&copy; 2025 HR Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetApprovalEmailTemplate(string username, string loginUrl)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #10B981; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f9f9f9; padding: 30px; }}
        .button {{ display: inline-block; padding: 12px 30px; background-color: #10B981; color: white; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Account Approved!</h1>
        </div>
        <div class=""content"">
            <h2>Hello {username},</h2>
            <p>Great news! Your account has been approved by our administrator.</p>
            <p>You can now log in and start using the HR Management System.</p>
            <p style=""text-align: center;"">
                <a href=""{loginUrl}"" class=""button"">Log In Now</a>
            </p>
            <p>If you have any questions or need assistance, please contact your system administrator.</p>
        </div>
        <div class=""footer"">
            <p>&copy; 2025 HR Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetRejectionEmailTemplate(string username, string? reason)
        {
            var reasonText = string.IsNullOrWhiteSpace(reason) 
                ? "No specific reason was provided." 
                : $"Reason: {reason}";

            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #EF4444; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f9f9f9; padding: 30px; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Account Registration Update</h1>
        </div>
        <div class=""content"">
            <h2>Hello {username},</h2>
            <p>Thank you for your interest in our HR Management System.</p>
            <p>Unfortunately, your account registration has not been approved at this time.</p>
            <p><strong>{reasonText}</strong></p>
            <p>If you believe this is an error or have questions, please contact your system administrator.</p>
        </div>
        <div class=""footer"">
            <p>&copy; 2025 HR Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetRoleChangeEmailTemplate(string username, string newRole, string changedBy)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #F59E0B; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f9f9f9; padding: 30px; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Role Update Notification</h1>
        </div>
        <div class=""content"">
            <h2>Hello {username},</h2>
            <p>Your role in the HR Management System has been updated.</p>
            <p><strong>New Role:</strong> {newRole}</p>
            <p><strong>Changed by:</strong> {changedBy}</p>
            <p>This change may affect your permissions and access to certain features.</p>
            <p>If you have questions about your new role, please contact your administrator.</p>
        </div>
        <div class=""footer"">
            <p>&copy; 2025 HR Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetPasswordResetEmailTemplate(string username, string resetUrl)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #4F46E5; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f9f9f9; padding: 30px; }}
        .button {{ display: inline-block; padding: 12px 30px; background-color: #4F46E5; color: white; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Password Reset Request</h1>
        </div>
        <div class=""content"">
            <h2>Hello {username},</h2>
            <p>We received a request to reset your password for your HR Management System account.</p>
            <p>To reset your password, please click the button below:</p>
            <p style=""text-align: center;"">
                <a href=""{resetUrl}"" class=""button"">Reset Password</a>
            </p>
            <p>Or copy and paste this link into your browser:</p>
            <p style=""word-break: break-all; color: #4F46E5;"">{resetUrl}</p>
            <p>This password reset link will expire in 1 hour.</p>
            <p><strong>If you did not request a password reset, please ignore this email and your password will remain unchanged.</strong></p>
        </div>
        <div class=""footer"">
            <p>&copy; 2025 HR Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetAccountActivatedEmailTemplate(string username, string activatedBy, string loginUrl)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #10B981; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f9f9f9; padding: 30px; }}
        .button {{ display: inline-block; padding: 12px 30px; background-color: #10B981; color: white; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Account Activated!</h1>
        </div>
        <div class=""content"">
            <h2>Hello {username},</h2>
            <p>Your account has been <strong>activated</strong> by {activatedBy}.</p>
            <p>You now have access to the HR Management System and can log in to use all available features.</p>
            <p style=""text-align: center;"">
                <a href=""{loginUrl}"" class=""button"">Log In Now</a>
            </p>
            <p>If you have any questions or need assistance, please contact your system administrator.</p>
        </div>
        <div class=""footer"">
            <p>&copy; 2025 HR Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetAccountDeactivatedEmailTemplate(string username, string deactivatedBy, string? reason)
        {
            var reasonText = string.IsNullOrWhiteSpace(reason) 
                ? "No specific reason was provided." 
                : $"Reason: {reason}";

            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #F59E0B; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f9f9f9; padding: 30px; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Account Deactivated</h1>
        </div>
        <div class=""content"">
            <h2>Hello {username},</h2>
            <p>Your account has been <strong>deactivated</strong> by {deactivatedBy}.</p>
            <p>You will no longer have access to the HR Management System until your account is reactivated.</p>
            <p><strong>{reasonText}</strong></p>
            <p>If you believe this is an error or have questions, please contact your system administrator.</p>
        </div>
        <div class=""footer"">
            <p>&copy; 2025 HR Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        public static string GetContractEmailTemplate(string employeeName, int contractId, string contractType, decimal salary, DateTime startDate, DateTime? endDate)
        {
            var endDateText = endDate.HasValue ? endDate.Value.ToString("MMMM d, yyyy") : "Permanent";
            var salaryText = salary.ToString("C");

            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #06B6D4; color: white; padding: 20px; text-align: center; }}
        .content {{ background-color: #f9f9f9; padding: 30px; }}
        .contract-details {{ background-color: white; padding: 20px; border-radius: 5px; margin: 20px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; padding: 10px 0; border-bottom: 1px solid #eee; }}
        .detail-label {{ font-weight: bold; color: #666; }}
        .detail-value {{ color: #333; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Contract Information</h1>
        </div>
        <div class=""content"">
            <h2>Hello {employeeName},</h2>
            <p>This email contains your contract information from the HR Management System.</p>
            <div class=""contract-details"">
                <div class=""detail-row"">
                    <span class=""detail-label"">Contract ID:</span>
                    <span class=""detail-value"">#{contractId}</span>
                </div>
                <div class=""detail-row"">
                    <span class=""detail-label"">Contract Type:</span>
                    <span class=""detail-value"">{contractType}</span>
                </div>
                <div class=""detail-row"">
                    <span class=""detail-label"">Salary:</span>
                    <span class=""detail-value"">{salaryText}</span>
                </div>
                <div class=""detail-row"">
                    <span class=""detail-label"">Start Date:</span>
                    <span class=""detail-value"">{startDate:MMMM d, yyyy}</span>
                </div>
                <div class=""detail-row"">
                    <span class=""detail-label"">End Date:</span>
                    <span class=""detail-value"">{endDateText}</span>
                </div>
            </div>
            <p>Please log in to the HR Management System to view the complete contract details and download a copy if needed.</p>
            <p>If you have any questions about your contract, please contact your HR department.</p>
        </div>
        <div class=""footer"">
            <p>&copy; 2025 HR Management System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
