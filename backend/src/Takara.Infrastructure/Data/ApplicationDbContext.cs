using Microsoft.EntityFrameworkCore;
using Takara.Application.Interfaces;
using Takara.Domain.Common;
using Takara.Domain.Entities;

namespace Takara.Infrastructure.Data;

/// <summary>
/// Contexte de base de données principal avec support Multi-Tenancy.
/// Utilise des Global Query Filters pour filtrer automatiquement les données par SchoolId.
/// </summary>
public class ApplicationDbContext : DbContext
{
    private readonly ITenantService _tenantService;
    
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantService tenantService) : base(options)
    {
        _tenantService = tenantService;
    }
    
    // DbSets
    public DbSet<School> Schools => Set<School>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Period> Periods => Set<Period>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // ===== CONFIGURATION DES ENTITÉS =====
        
        // School (Tenant)
        modelBuilder.Entity<School>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.Code).IsUnique();
        });
        
        // Student
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Matricule).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => new { e.SchoolId, e.Matricule }).IsUnique();
            
            entity.HasOne(e => e.School)
                .WithMany(s => s.Students)
                .HasForeignKey(e => e.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(e => e.Classroom)
                .WithMany(c => c.Students)
                .HasForeignKey(e => e.ClassroomId)
                .OnDelete(DeleteBehavior.SetNull);
        });
        
        // Classroom
        modelBuilder.Entity<Classroom>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.AcademicYear).IsRequired().HasMaxLength(20);
            
            entity.HasOne(e => e.School)
                .WithMany(s => s.Classrooms)
                .HasForeignKey(e => e.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        // Subject
        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(20);
            
            entity.HasOne(e => e.School)
                .WithMany(s => s.Subjects)
                .HasForeignKey(e => e.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        // Course (Liaison Classroom-Subject avec Coefficient)
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.ClassroomId, e.SubjectId, e.SchoolId }).IsUnique();
            
            entity.HasOne(e => e.School)
                .WithMany()
                .HasForeignKey(e => e.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(e => e.Classroom)
                .WithMany(c => c.Courses)
                .HasForeignKey(e => e.ClassroomId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Subject)
                .WithMany(s => s.Courses)
                .HasForeignKey(e => e.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        // Grade
        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Value).HasPrecision(5, 2);
            
            entity.HasOne(e => e.School)
                .WithMany()
                .HasForeignKey(e => e.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(e => e.Student)
                .WithMany(s => s.Grades)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Course)
                .WithMany(c => c.Grades)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Period)
                .WithMany(p => p.Grades)
                .HasForeignKey(e => e.PeriodId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        // Period
        modelBuilder.Entity<Period>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.AcademicYear).IsRequired().HasMaxLength(20);
            
            entity.HasOne(e => e.School)
                .WithMany()
                .HasForeignKey(e => e.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        // ===== GLOBAL QUERY FILTERS POUR LE MULTI-TENANCY =====
        // Ces filtres s'appliquent automatiquement à toutes les requêtes
        // pour isoler les données de chaque école.
        
        var currentSchoolId = _tenantService.GetCurrentSchoolId();
        
        modelBuilder.Entity<Student>()
            .HasQueryFilter(e => e.SchoolId == currentSchoolId);
            
        modelBuilder.Entity<Classroom>()
            .HasQueryFilter(e => e.SchoolId == currentSchoolId);
            
        modelBuilder.Entity<Subject>()
            .HasQueryFilter(e => e.SchoolId == currentSchoolId);
            
        modelBuilder.Entity<Course>()
            .HasQueryFilter(e => e.SchoolId == currentSchoolId);
            
        modelBuilder.Entity<Grade>()
            .HasQueryFilter(e => e.SchoolId == currentSchoolId);
            
        modelBuilder.Entity<Period>()
            .HasQueryFilter(e => e.SchoolId == currentSchoolId);
    }
    
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Définit automatiquement le SchoolId pour les nouvelles entités
        var currentSchoolId = _tenantService.GetCurrentSchoolId();
        
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.SchoolId = currentSchoolId;
                entry.Entity.CreatedAt = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
        
        return base.SaveChangesAsync(cancellationToken);
    }
}
