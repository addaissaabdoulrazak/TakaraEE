using Takara.Domain.Common;

namespace Takara.Domain.Entities;

/// <summary>
/// Représente une classe (salle de classe / niveau).
/// Exemples: 6ème A, 5ème B, Seconde C, Terminale D
/// </summary>
public class Classroom : BaseEntity
{
    /// <summary>
    /// Nom de la classe (ex: "6ème A", "Seconde C")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Niveau d'étude
    /// </summary>
    public EducationLevel Level { get; set; }
    
    /// <summary>
    /// Série (pour le lycée: A, C, D, etc.)
    /// </summary>
    public string? Series { get; set; }
    
    /// <summary>
    /// Année scolaire (ex: "2024-2025")
    /// </summary>
    public string AcademicYear { get; set; } = string.Empty;
    
    /// <summary>
    /// Capacité maximale de la classe
    /// </summary>
    public int Capacity { get; set; } = 60;
    
    /// <summary>
    /// Professeur principal (nom)
    /// </summary>
    public string? MainTeacher { get; set; }
    
    /// <summary>
    /// Salle de classe physique
    /// </summary>
    public string? RoomNumber { get; set; }
    
    // Navigation properties
    public virtual School School { get; set; } = null!;
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}

/// <summary>
/// Niveaux d'étude au Niger (Collège et Lycée)
/// </summary>
public enum EducationLevel
{
    // Collège
    Sixieme,    // 6ème
    Cinquieme,  // 5ème
    Quatrieme,  // 4ème
    Troisieme,  // 3ème (BEPC)
    
    // Lycée
    Seconde,    // 2nde
    Premiere,   // 1ère
    Terminale   // Tle (BAC)
}
