using Microsoft.AspNetCore.Http;
using Takara.Application.Interfaces;

namespace Takara.Infrastructure.Services;

/// <summary>
/// Service pour gérer le tenant (école) actuel.
/// Récupère le SchoolId depuis les claims de l'utilisateur ou les headers HTTP.
/// </summary>
public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private int? _currentSchoolId;
    
    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    
    public int GetCurrentSchoolId()
    {
        if (_currentSchoolId.HasValue)
            return _currentSchoolId.Value;
            
        var httpContext = _httpContextAccessor.HttpContext;
        
        if (httpContext == null)
            return 0;
        
        // Option 1: Récupérer depuis les claims de l'utilisateur authentifié
        var schoolIdClaim = httpContext.User?.FindFirst("school_id")?.Value;
        if (!string.IsNullOrEmpty(schoolIdClaim) && int.TryParse(schoolIdClaim, out var schoolIdFromClaim))
        {
            return schoolIdFromClaim;
        }
        
        // Option 2: Récupérer depuis le header HTTP (pour les API keys)
        if (httpContext.Request.Headers.TryGetValue("X-School-Id", out var schoolIdHeader))
        {
            if (int.TryParse(schoolIdHeader.FirstOrDefault(), out var schoolIdFromHeader))
            {
                return schoolIdFromHeader;
            }
        }
        
        // Option 3: Récupérer depuis le sous-domaine (ex: lycee-kassai.takara.ne)
        var host = httpContext.Request.Host.Host;
        // Implémenter la logique de résolution du sous-domaine si nécessaire
        
        return 0;
    }
    
    public void SetCurrentSchoolId(int schoolId)
    {
        _currentSchoolId = schoolId;
    }
}
