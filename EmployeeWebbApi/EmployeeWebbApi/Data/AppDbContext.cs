using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using MesClasses.Models;

namespace EmployeeWebbApi.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<Training> Trainings { get; set; }
        public DbSet<TrainingParticipant> TrainingParticipants { get; set; }
        public DbSet<PerformanceEvaluation> PerformanceEvaluations { get; set; }
        
        // New entities
        public DbSet<Project> Projects { get; set; }
        public DbSet<EmployeeProject> EmployeeProjects { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints
            modelBuilder.Entity<Employee>()
                .HasMany(e => e.Contracts)
                .WithOne(c => c.Employee)
                .HasForeignKey(c => c.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Employee>()
                .HasMany(e => e.Leaves)
                .WithOne(l => l.Employee)
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Training>()
                .HasMany(t => t.Participants)
                .WithOne(p => p.Training)
                .HasForeignKey(p => p.TrainingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TrainingParticipant>()
                .HasKey(tp => tp.TrainingParticipantId);

            modelBuilder.Entity<PerformanceEvaluation>()
                .HasOne(pe => pe.Employee)
                .WithMany(e => e.PerformanceEvaluations)
                .HasForeignKey(pe => pe.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure new entity relationships
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Position)
                .WithMany(p => p.Employees)
                .HasForeignKey(e => e.PositionId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<EmployeeProject>()
                .HasKey(ep => ep.Id);

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Project)
                .WithMany(p => p.EmployeeProjects)
                .HasForeignKey(ep => ep.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.Employee)
                .WithMany(e => e.Documents)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Employee)
                .WithMany(e => e.Notifications)
                .HasForeignKey(n => n.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Payroll>()
                .HasOne(p => p.Employee)
                .WithMany(e => e.Payrolls)
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Performance Indexes
            // Frequently queried foreign keys
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.DepartmentId)
                .HasDatabaseName("IX_Employee_DepartmentId");

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("IX_Employee_Email");

            modelBuilder.Entity<Contract>()
                .HasIndex(c => c.EmployeeId)
                .HasDatabaseName("IX_Contract_EmployeeId");

            modelBuilder.Entity<Contract>()
                .HasIndex(c => c.Status)
                .HasDatabaseName("IX_Contract_Status");

            modelBuilder.Entity<Leave>()
                .HasIndex(l => l.EmployeeId)
                .HasDatabaseName("IX_Leave_EmployeeId");

            modelBuilder.Entity<Leave>()
                .HasIndex(l => l.Status)
                .HasDatabaseName("IX_Leave_Status");

            modelBuilder.Entity<Payroll>()
                .HasIndex(p => p.EmployeeId)
                .HasDatabaseName("IX_Payroll_EmployeeId");

            modelBuilder.Entity<Payroll>()
                .HasIndex(p => p.PayDate)
                .HasDatabaseName("IX_Payroll_PayDate");

            modelBuilder.Entity<Document>()
                .HasIndex(d => d.EmployeeId)
                .HasDatabaseName("IX_Document_EmployeeId");

            modelBuilder.Entity<Notification>()
                .HasIndex(n => n.EmployeeId)
                .HasDatabaseName("IX_Notification_EmployeeId");

            modelBuilder.Entity<Notification>()
                .HasIndex(n => n.IsRead)
                .HasDatabaseName("IX_Notification_IsRead");

            modelBuilder.Entity<PerformanceEvaluation>()
                .HasIndex(pe => pe.EmployeeId)
                .HasDatabaseName("IX_PerformanceEvaluation_EmployeeId");

            modelBuilder.Entity<TrainingParticipant>()
                .HasIndex(tp => tp.TrainingId)
                .HasDatabaseName("IX_TrainingParticipant_TrainingId");

            modelBuilder.Entity<TrainingParticipant>()
                .HasIndex(tp => tp.EmployeeId)
                .HasDatabaseName("IX_TrainingParticipant_EmployeeId");

            modelBuilder.Entity<AuditLog>()
                .HasIndex(a => a.UserId)
                .HasDatabaseName("IX_AuditLog_UserId");

            modelBuilder.Entity<AuditLog>()
                .HasIndex(a => a.Timestamp)
                .HasDatabaseName("IX_AuditLog_Timestamp");

            // ApplicationUser indexes for performance
            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("IX_ApplicationUser_Email");

            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.IsActive)
                .HasDatabaseName("IX_ApplicationUser_IsActive");

            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.IsApproved)
                .HasDatabaseName("IX_ApplicationUser_IsApproved");
        }
    }
}
