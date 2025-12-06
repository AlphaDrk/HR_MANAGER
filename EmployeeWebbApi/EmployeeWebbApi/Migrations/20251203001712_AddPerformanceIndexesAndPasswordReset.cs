using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeWebbApi.Migrations
{
    /// <inheritdoc />
    public partial class AddPerformanceIndexesAndPasswordReset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_TrainingParticipants_TrainingId",
                table: "TrainingParticipants",
                newName: "IX_TrainingParticipant_TrainingId");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingParticipants_EmployeeId",
                table: "TrainingParticipants",
                newName: "IX_TrainingParticipant_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_PerformanceEvaluations_EmployeeId",
                table: "PerformanceEvaluations",
                newName: "IX_PerformanceEvaluation_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Payrolls_EmployeeId",
                table: "Payrolls",
                newName: "IX_Payroll_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Notifications_EmployeeId",
                table: "Notifications",
                newName: "IX_Notification_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Leaves_EmployeeId",
                table: "Leaves",
                newName: "IX_Leave_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Employees_DepartmentId",
                table: "Employees",
                newName: "IX_Employee_DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Documents_EmployeeId",
                table: "Documents",
                newName: "IX_Document_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Contracts_EmployeeId",
                table: "Contracts",
                newName: "IX_Contract_EmployeeId");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employees",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "AuditLogs",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "PasswordResetToken",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PasswordResetTokenExpiry",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payroll_PayDate",
                table: "Payrolls",
                column: "PayDate");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_IsRead",
                table: "Notifications",
                column: "IsRead");

            migrationBuilder.CreateIndex(
                name: "IX_Leave_Status",
                table: "Leaves",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Employee_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contract_Status",
                table: "Contracts",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_Timestamp",
                table: "AuditLogs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationUser_Email",
                table: "AspNetUsers",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationUser_IsActive",
                table: "AspNetUsers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationUser_IsApproved",
                table: "AspNetUsers",
                column: "IsApproved");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payroll_PayDate",
                table: "Payrolls");

            migrationBuilder.DropIndex(
                name: "IX_Notification_IsRead",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Leave_Status",
                table: "Leaves");

            migrationBuilder.DropIndex(
                name: "IX_Employee_Email",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Contract_Status",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_AuditLog_Timestamp",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLog_UserId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationUser_Email",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationUser_IsActive",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationUser_IsApproved",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PasswordResetToken",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PasswordResetTokenExpiry",
                table: "AspNetUsers");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingParticipant_TrainingId",
                table: "TrainingParticipants",
                newName: "IX_TrainingParticipants_TrainingId");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingParticipant_EmployeeId",
                table: "TrainingParticipants",
                newName: "IX_TrainingParticipants_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_PerformanceEvaluation_EmployeeId",
                table: "PerformanceEvaluations",
                newName: "IX_PerformanceEvaluations_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Payroll_EmployeeId",
                table: "Payrolls",
                newName: "IX_Payrolls_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Notification_EmployeeId",
                table: "Notifications",
                newName: "IX_Notifications_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Leave_EmployeeId",
                table: "Leaves",
                newName: "IX_Leaves_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Employee_DepartmentId",
                table: "Employees",
                newName: "IX_Employees_DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Document_EmployeeId",
                table: "Documents",
                newName: "IX_Documents_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Contract_EmployeeId",
                table: "Contracts",
                newName: "IX_Contracts_EmployeeId");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "AuditLogs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
