using Takara.Domain.Common;

namespace Takara.Domain.Entities;

/// <summary>
/// Représente une période scolaire (Trimestre ou Semestre).
/// </summary>
public class Period : BaseEntity
{
    /// <summary>
    /// Nom de la période (ex: "1er Trimestre", "2ème Semestre")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Année scolaire (ex: "2024-2025")
    /// </summary>
    public string AcademicYear { get; set; } = string.Empty;
    
    /// <summary>
    /// Type de période
    /// </summary>
    public PeriodType Type { get; set; }
    
    /// <summary>
    /// Numéro de la période dans l'année (1, 2, 3 pour trimestre)
    /// </summary>
    public int Number { get; set; }
    
    /// <summary>
    /// Date de début
    /// </summary>
    public DateTime StartDate { get; set; }
    
    /// <summary>
    /// Date de fin
    /// </summary>
    public DateTime EndDate { get; set; }
    
    /// <summary>
    /// Indique si la période est actuellement active
    /// </summary>
    public bool IsCurrent { get; set; }
    
    // Navigation properties
    public virtual School School { get; set; } = null!;
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}

public enum PeriodType
{
    Trimester,  // Trimestre (système le plus courant au Niger)
    Semester    // Semestre
}
