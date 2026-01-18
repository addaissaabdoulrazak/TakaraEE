using Microsoft.AspNetCore.Mvc;
using Takara.Application.Interfaces;

namespace Takara.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    private readonly IGradeCalculationService _gradeCalculationService;
    
    public GradesController(IGradeCalculationService gradeCalculationService)
    {
        _gradeCalculationService = gradeCalculationService;
    }
    
    /// <summary>
    /// Génère le bulletin de notes d'un élève pour une période donnée.
    /// </summary>
    /// <param name="studentId">ID de l'élève</param>
    /// <param name="periodId">ID de la période</param>
    [HttpGet("report-card/{studentId}/{periodId}")]
    [ProducesResponseType(typeof(ReportCardDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReportCardDto>> GetReportCard(int studentId, int periodId)
    {
        try
        {
            var reportCard = await _gradeCalculationService.CalculateStudentAverageAsync(studentId, periodId);
            return Ok(reportCard);
        }
        catch (ArgumentException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
    
    /// <summary>
    /// Récupère le classement d'une classe pour une période donnée.
    /// </summary>
    /// <param name="classroomId">ID de la classe</param>
    /// <param name="periodId">ID de la période</param>
    [HttpGet("ranking/{classroomId}/{periodId}")]
    [ProducesResponseType(typeof(List<StudentRankingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<StudentRankingDto>>> GetClassRanking(int classroomId, int periodId)
    {
        var ranking = await _gradeCalculationService.CalculateClassRankingAsync(classroomId, periodId);
        return Ok(ranking);
    }
}
