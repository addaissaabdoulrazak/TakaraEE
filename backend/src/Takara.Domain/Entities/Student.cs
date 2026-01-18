using Takara.Domain.Common;

namespace Takara.Domain.Entities;

/// <summary>
/// Représente un élève inscrit dans l'établissement.
/// Contexte Niger : Inclut le matricule national et les informations spécifiques.
/// </summary>
public class Student : BaseEntity
{
    /// <summary>
    /// Matricule de l'élève (format spécifique Niger)
    /// Exemple: "2024-LKN-001" (Année-CodeÉtablissement-Numéro)
    /// </summary>
    public string Matricule { get; set; } = string.Empty;
    
    /// <summary>
    /// Nom de famille
    /// </summary>
    public string LastName { get; set; } = string.Empty;
    
    /// <summary>
    /// Prénom(s)
    /// </summary>
    public string FirstName { get; set; } = string.Empty;
    
    /// <summary>
    /// Date de naissance
    /// </summary>
    public DateTime DateOfBirth { get; set; }
    
    /// <summary>
    /// Lieu de naissance
    /// </summary>
    public string? PlaceOfBirth { get; set; }
    
    /// <summary>
    /// Genre (Masculin/Féminin)
    /// </summary>
    public Gender Gender { get; set; }
    
    /// <summary>
    /// Nationalité (par défaut Nigérienne)
    /// </summary>
    public string Nationality { get; set; } = "Nigérienne";
    
    /// <summary>
    /// Adresse du domicile
    /// </summary>
    public string? Address { get; set; }
    
    /// <summary>
    /// Téléphone du parent/tuteur
    /// </summary>
    public string? ParentPhone { get; set; }
    
    /// <summary>
    /// Nom du père
    /// </summary>
    public string? FatherName { get; set; }
    
    /// <summary>
    /// Nom de la mère
    /// </summary>
    public string? MotherName { get; set; }
    
    /// <summary>
    /// Photo de l'élève (chemin ou URL)
    /// </summary>
    public string? PhotoUrl { get; set; }
    
    /// <summary>
    /// Date d'inscription
    /// </summary>
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Statut de l'élève
    /// </summary>
    public StudentStatus Status { get; set; } = StudentStatus.Active;
    
    /// <summary>
    /// Identifiant de la classe actuelle
    /// </summary>
    public int? ClassroomId { get; set; }
    
    // Navigation properties
    public virtual School School { get; set; } = null!;
    public virtual Classroom? Classroom { get; set; }
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}

public enum Gender
{
    Male,
    Female
}

public enum StudentStatus
{
    Active,
    Inactive,
    Graduated,
    Transferred,
    Expelled
}
