namespace Takara.Application.Interfaces;

/// <summary>
/// Interface pour récupérer le tenant (école) actuel.
/// Utilisé pour le filtrage automatique des données par école.
/// </summary>
public interface ITenantService
{
    /// <summary>
    /// Récupère l'identifiant de l'école actuelle depuis le contexte HTTP.
    /// </summary>
    int GetCurrentSchoolId();
    
    /// <summary>
    /// Définit l'identifiant de l'école pour le contexte actuel.
    /// </summary>
    void SetCurrentSchoolId(int schoolId);
}
