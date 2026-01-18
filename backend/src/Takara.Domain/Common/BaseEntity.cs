namespace Takara.Domain.Common;

/// <summary>
/// Entité de base pour le multi-tenancy.
/// Toutes les entités héritent de cette classe pour inclure le SchoolId.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    
    /// <summary>
    /// Identifiant de l'école (Tenant) pour la séparation des données
    /// </summary>
    public int SchoolId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
