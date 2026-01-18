using Takara.Domain.Entities;

namespace Takara.Application.Interfaces;

/// <summary>
/// Interface pour le contexte de base de données.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<School> Schools { get; }
    DbSet<Student> Students { get; }
    DbSet<Classroom> Classrooms { get; }
    DbSet<Subject> Subjects { get; }
    DbSet<Course> Courses { get; }
    DbSet<Grade> Grades { get; }
    DbSet<Period> Periods { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

// Ce using est nécessaire pour DbSet
public class DbSet<T> where T : class { }
