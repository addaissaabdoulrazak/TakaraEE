using Takara.Domain.Common;

namespace Takara.Domain.Entities;

/// <summary>
/// Représente une note obtenue par un élève.
/// </summary>
public class Grade : BaseEntity
{
    /// <summary>
    /// Identifiant de l'élève
    /// </summary>
    public int StudentId { get; set; }
    
    /// <summary>
    /// Identifiant du cours (liaison Classe-Matière)
    /// </summary>
    public int CourseId { get; set; }
    
    /// <summary>
    /// Identifiant de la période (trimestre/semestre)
    /// </summary>
    public int PeriodId { get; set; }
    
    /// <summary>
    /// Valeur de la note (sur 20)
    /// </summary>
    public decimal Value { get; set; }
    
    /// <summary>
    /// Type d'évaluation
    /// </summary>
    public GradeType Type { get; set; }
    
    /// <summary>
    /// Description ou commentaire sur la note
    /// </summary>
    public string? Comment { get; set; }
    
    /// <summary>
    /// Date de l'évaluation
    /// </summary>
    public DateTime EvaluationDate { get; set; }
    
    // Navigation properties
    public virtual School School { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
    public virtual Course Course { get; set; } = null!;
    public virtual Period Period { get; set; } = null!;
}

public enum GradeType
{
    Interrogation,  // Interrogation écrite/orale
    Devoir,         // Devoir surveillé
    Composition,    // Composition trimestrielle
    TP,             // Travaux pratiques
    Oral,           // Évaluation orale
    Projet          // Projet/Exposé
}
