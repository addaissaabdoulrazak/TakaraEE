using Takara.Domain.Entities;

namespace Takara.Application.Interfaces;

/// <summary>
/// Interface pour le service de calcul des notes.
/// </summary>
public interface IGradeCalculationService
{
    /// <summary>
    /// Calcule la moyenne générale d'un élève pour une période donnée.
    /// </summary>
    Task<ReportCardDto> CalculateStudentAverageAsync(int studentId, int periodId);
    
    /// <summary>
    /// Calcule le classement d'une classe pour une période donnée.
    /// </summary>
    Task<List<StudentRankingDto>> CalculateClassRankingAsync(int classroomId, int periodId);
}

/// <summary>
/// DTO représentant le bulletin de notes d'un élève.
/// </summary>
public class ReportCardDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Matricule { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string PeriodName { get; set; } = string.Empty;
    public string AcademicYear { get; set; } = string.Empty;
    
    /// <summary>
    /// Moyenne générale pondérée
    /// </summary>
    public decimal GeneralAverage { get; set; }
    
    /// <summary>
    /// Rang de l'élève dans sa classe
    /// </summary>
    public int? Rank { get; set; }
    
    /// <summary>
    /// Nombre total d'élèves dans la classe
    /// </summary>
    public int TotalStudents { get; set; }
    
    /// <summary>
    /// Somme des coefficients
    /// </summary>
    public int TotalCoefficients { get; set; }
    
    /// <summary>
    /// Appréciation générale
    /// </summary>
    public string? Appreciation { get; set; }
    
    /// <summary>
    /// Liste des résultats par matière
    /// </summary>
    public List<SubjectResultDto> SubjectResults { get; set; } = new();
}

/// <summary>
/// DTO représentant le résultat d'une matière.
/// </summary>
public class SubjectResultDto
{
    public int CourseId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public int Coefficient { get; set; }
    
    /// <summary>
    /// Moyenne de la matière
    /// </summary>
    public decimal Average { get; set; }
    
    /// <summary>
    /// Moyenne pondérée (Moyenne * Coefficient)
    /// </summary>
    public decimal WeightedAverage { get; set; }
    
    /// <summary>
    /// Liste des notes pour cette matière
    /// </summary>
    public List<GradeDetailDto> Grades { get; set; } = new();
    
    /// <summary>
    /// Rang dans la matière (optionnel)
    /// </summary>
    public int? SubjectRank { get; set; }
    
    /// <summary>
    /// Appréciation du professeur
    /// </summary>
    public string? TeacherComment { get; set; }
}

/// <summary>
/// DTO représentant le détail d'une note.
/// </summary>
public class GradeDetailDto
{
    public int GradeId { get; set; }
    public decimal Value { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime EvaluationDate { get; set; }
    public string? Comment { get; set; }
}

/// <summary>
/// DTO pour le classement des élèves.
/// </summary>
public class StudentRankingDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Matricule { get; set; } = string.Empty;
    public decimal GeneralAverage { get; set; }
    public int Rank { get; set; }
}
