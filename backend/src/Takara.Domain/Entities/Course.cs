using Takara.Domain.Common;

namespace Takara.Domain.Entities;

/// <summary>
/// Représente la liaison entre une Classe et une Matière.
/// Contient le coefficient spécifique à cette classe pour cette matière.
/// Au Niger, les coefficients varient selon le niveau et la série.
/// </summary>
public class Course : BaseEntity
{
    /// <summary>
    /// Identifiant de la classe
    /// </summary>
    public int ClassroomId { get; set; }
    
    /// <summary>
    /// Identifiant de la matière
    /// </summary>
    public int SubjectId { get; set; }
    
    /// <summary>
    /// Coefficient de la matière pour cette classe.
    /// Exemple: Maths en Terminale D = Coef 5, en Terminale A = Coef 2
    /// </summary>
    public int Coefficient { get; set; } = 1;
    
    /// <summary>
    /// Nombre d'heures par semaine
    /// </summary>
    public int WeeklyHours { get; set; }
    
    /// <summary>
    /// Nom du professeur enseignant cette matière dans cette classe
    /// </summary>
    public string? TeacherName { get; set; }
    
    /// <summary>
    /// Indique si ce cours est actif pour l'année scolaire en cours
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public virtual School School { get; set; } = null!;
    public virtual Classroom Classroom { get; set; } = null!;
    public virtual Subject Subject { get; set; } = null!;
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
