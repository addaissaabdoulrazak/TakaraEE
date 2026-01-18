using Takara.Domain.Common;

namespace Takara.Domain.Entities;

/// <summary>
/// Représente une matière globale enseignée.
/// Exemples: Mathématiques, Français, Physique-Chimie, SVT, Histoire-Géographie
/// </summary>
public class Subject : BaseEntity
{
    /// <summary>
    /// Nom de la matière (ex: "Mathématiques")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Code court de la matière (ex: "MATH", "FR", "PC")
    /// </summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>
    /// Description de la matière
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Catégorie de la matière (Scientifique, Littéraire, etc.)
    /// </summary>
    public SubjectCategory Category { get; set; }
    
    // Navigation properties
    public virtual School School { get; set; } = null!;
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}

public enum SubjectCategory
{
    Scientific,     // Mathématiques, Physique-Chimie, SVT
    Literary,       // Français, Philosophie, Langues
    SocialScience,  // Histoire-Géographie, Éducation Civique
    Technical,      // Informatique, Dessin technique
    Physical,       // EPS
    Other
}
