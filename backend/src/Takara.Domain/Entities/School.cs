namespace Takara.Domain.Entities;

/// <summary>
/// Représente une école (Tenant principal du système).
/// Chaque école est isolée et possède ses propres données.
/// </summary>
public class School
{
    public int Id { get; set; }
    
    /// <summary>
    /// Nom de l'établissement (ex: "Lycée Kassaï de Niamey")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Code unique de l'établissement
    /// </summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>
    /// Adresse de l'établissement
    /// </summary>
    public string? Address { get; set; }
    
    /// <summary>
    /// Ville
    /// </summary>
    public string? City { get; set; }
    
    /// <summary>
    /// Région du Niger (Niamey, Dosso, Maradi, Tahoua, Zinder, Agadez, Diffa, Tillabéri)
    /// </summary>
    public string? Region { get; set; }
    
    /// <summary>
    /// Numéro de téléphone
    /// </summary>
    public string? Phone { get; set; }
    
    /// <summary>
    /// Email de contact
    /// </summary>
    public string? Email { get; set; }
    
    /// <summary>
    /// Type d'établissement (Collège, Lycée, Collège-Lycée)
    /// </summary>
    public SchoolType Type { get; set; }
    
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    public virtual ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}

public enum SchoolType
{
    College,
    Lycee,
    CollegeLycee
}
