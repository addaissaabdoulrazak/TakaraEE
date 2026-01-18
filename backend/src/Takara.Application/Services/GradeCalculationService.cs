using Microsoft.EntityFrameworkCore;
using Takara.Application.Interfaces;
using Takara.Domain.Entities;
using Takara.Infrastructure.Data;

namespace Takara.Application.Services;

/// <summary>
/// Service de calcul des notes et moyennes.
/// Implémente la logique métier spécifique au système éducatif nigérien.
/// </summary>
public class GradeCalculationService : IGradeCalculationService
{
    private readonly ApplicationDbContext _context;
    
    public GradeCalculationService(ApplicationDbContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Calcule la moyenne générale pondérée d'un élève pour une période donnée.
    /// 
    /// Formule Niger:
    /// Moyenne Générale = Σ(Moyenne_Matière × Coefficient) / Σ(Coefficients)
    /// </summary>
    public async Task<ReportCardDto> CalculateStudentAverageAsync(int studentId, int periodId)
    {
        // Récupère l'élève avec sa classe
        var student = await _context.Students
            .Include(s => s.Classroom)
            .FirstOrDefaultAsync(s => s.Id == studentId)
            ?? throw new ArgumentException($"Élève non trouvé avec l'ID: {studentId}");
        
        // Récupère la période
        var period = await _context.Periods
            .FirstOrDefaultAsync(p => p.Id == periodId)
            ?? throw new ArgumentException($"Période non trouvée avec l'ID: {periodId}");
        
        // Récupère toutes les notes de l'élève pour cette période
        // avec les informations du cours (matière + coefficient)
        var gradesWithCourses = await _context.Grades
            .Include(g => g.Course)
                .ThenInclude(c => c.Subject)
            .Where(g => g.StudentId == studentId && g.PeriodId == periodId)
            .ToListAsync();
        
        // Groupe les notes par matière (Course) pour calculer la moyenne par matière
        var subjectResults = gradesWithCourses
            .GroupBy(g => g.Course)
            .Select(group =>
            {
                var course = group.Key;
                var grades = group.ToList();
                
                // Calcul de la moyenne de la matière
                // On peut pondérer différemment selon le type (Composition compte plus)
                var subjectAverage = CalculateSubjectAverage(grades);
                
                return new SubjectResultDto
                {
                    CourseId = course.Id,
                    SubjectName = course.Subject.Name,
                    SubjectCode = course.Subject.Code,
                    Coefficient = course.Coefficient,
                    Average = Math.Round(subjectAverage, 2),
                    WeightedAverage = Math.Round(subjectAverage * course.Coefficient, 2),
                    Grades = grades.Select(g => new GradeDetailDto
                    {
                        GradeId = g.Id,
                        Value = g.Value,
                        Type = g.Type.ToString(),
                        EvaluationDate = g.EvaluationDate,
                        Comment = g.Comment
                    }).OrderByDescending(g => g.EvaluationDate).ToList()
                };
            })
            .OrderBy(sr => sr.SubjectName)
            .ToList();
        
        // Calcul de la moyenne générale pondérée
        var totalCoefficients = subjectResults.Sum(sr => sr.Coefficient);
        var totalWeightedSum = subjectResults.Sum(sr => sr.WeightedAverage);
        
        // Gestion du cas où la somme des coefficients est zéro
        decimal generalAverage = 0;
        if (totalCoefficients > 0)
        {
            generalAverage = Math.Round(totalWeightedSum / totalCoefficients, 2);
        }
        
        // Calcul du rang si possible
        int? rank = null;
        int totalStudents = 0;
        
        if (student.ClassroomId.HasValue)
        {
            var classRanking = await CalculateClassRankingAsync(student.ClassroomId.Value, periodId);
            totalStudents = classRanking.Count;
            rank = classRanking.FirstOrDefault(r => r.StudentId == studentId)?.Rank;
        }
        
        // Génération de l'appréciation automatique
        var appreciation = GenerateAppreciation(generalAverage, rank, totalStudents);
        
        return new ReportCardDto
        {
            StudentId = studentId,
            StudentName = $"{student.LastName} {student.FirstName}",
            Matricule = student.Matricule,
            ClassName = student.Classroom?.Name ?? "Non affecté",
            PeriodName = period.Name,
            AcademicYear = period.AcademicYear,
            GeneralAverage = generalAverage,
            Rank = rank,
            TotalStudents = totalStudents,
            TotalCoefficients = totalCoefficients,
            Appreciation = appreciation,
            SubjectResults = subjectResults
        };
    }
    
    /// <summary>
    /// Calcule le classement de tous les élèves d'une classe pour une période.
    /// </summary>
    public async Task<List<StudentRankingDto>> CalculateClassRankingAsync(int classroomId, int periodId)
    {
        // Récupère tous les élèves de la classe
        var students = await _context.Students
            .Where(s => s.ClassroomId == classroomId && s.Status == StudentStatus.Active)
            .ToListAsync();
        
        var rankings = new List<(int StudentId, string Name, string Matricule, decimal Average)>();
        
        foreach (var student in students)
        {
            // Récupère les notes de chaque élève
            var grades = await _context.Grades
                .Include(g => g.Course)
                .Where(g => g.StudentId == student.Id && g.PeriodId == periodId)
                .ToListAsync();
            
            if (!grades.Any())
            {
                rankings.Add((student.Id, $"{student.LastName} {student.FirstName}", student.Matricule, 0));
                continue;
            }
            
            // Calcul de la moyenne pondérée pour cet élève
            var subjectAverages = grades
                .GroupBy(g => g.Course)
                .Select(group =>
                {
                    var avg = CalculateSubjectAverage(group.ToList());
                    return new { Coefficient = group.Key.Coefficient, WeightedAvg = avg * group.Key.Coefficient };
                })
                .ToList();
            
            var totalCoeff = subjectAverages.Sum(sa => sa.Coefficient);
            var totalWeighted = subjectAverages.Sum(sa => sa.WeightedAvg);
            
            var generalAverage = totalCoeff > 0 ? totalWeighted / totalCoeff : 0;
            
            rankings.Add((
                student.Id,
                $"{student.LastName} {student.FirstName}",
                student.Matricule,
                Math.Round(generalAverage, 2)
            ));
        }
        
        // Tri par moyenne décroissante et attribution du rang
        var sortedRankings = rankings
            .OrderByDescending(r => r.Average)
            .Select((r, index) => new StudentRankingDto
            {
                StudentId = r.StudentId,
                StudentName = r.Name,
                Matricule = r.Matricule,
                GeneralAverage = r.Average,
                Rank = index + 1
            })
            .ToList();
        
        // Gestion des ex-æquo (même moyenne = même rang)
        for (int i = 1; i < sortedRankings.Count; i++)
        {
            if (sortedRankings[i].GeneralAverage == sortedRankings[i - 1].GeneralAverage)
            {
                sortedRankings[i].Rank = sortedRankings[i - 1].Rank;
            }
        }
        
        return sortedRankings;
    }
    
    /// <summary>
    /// Calcule la moyenne d'une matière en tenant compte du type d'évaluation.
    /// Au Niger, la Composition compte généralement plus que les interrogations.
    /// </summary>
    private static decimal CalculateSubjectAverage(List<Grade> grades)
    {
        if (!grades.Any())
            return 0;
        
        // Pondération par type d'évaluation (système nigérien typique)
        // Composition: 60%, Devoirs: 30%, Interrogations: 10%
        var compositions = grades.Where(g => g.Type == GradeType.Composition).ToList();
        var devoirs = grades.Where(g => g.Type == GradeType.Devoir).ToList();
        var interrogations = grades.Where(g => 
            g.Type == GradeType.Interrogation || 
            g.Type == GradeType.Oral ||
            g.Type == GradeType.TP ||
            g.Type == GradeType.Projet).ToList();
        
        decimal compositionAvg = compositions.Any() ? compositions.Average(g => g.Value) : 0;
        decimal devoirAvg = devoirs.Any() ? devoirs.Average(g => g.Value) : 0;
        decimal interrogationAvg = interrogations.Any() ? interrogations.Average(g => g.Value) : 0;
        
        // Si pas de composition, on fait une moyenne simple
        if (!compositions.Any())
        {
            return grades.Average(g => g.Value);
        }
        
        // Calcul avec pondération
        decimal total = 0;
        decimal weight = 0;
        
        if (compositions.Any())
        {
            total += compositionAvg * 0.6m;
            weight += 0.6m;
        }
        
        if (devoirs.Any())
        {
            total += devoirAvg * 0.3m;
            weight += 0.3m;
        }
        
        if (interrogations.Any())
        {
            total += interrogationAvg * 0.1m;
            weight += 0.1m;
        }
        
        return weight > 0 ? total / weight : 0;
    }
    
    /// <summary>
    /// Génère une appréciation automatique basée sur la moyenne et le rang.
    /// </summary>
    private static string GenerateAppreciation(decimal average, int? rank, int totalStudents)
    {
        // Appréciation basée sur la moyenne
        var appreciation = average switch
        {
            >= 16 => "Excellent travail. Félicitations !",
            >= 14 => "Très bon travail. Continuez ainsi.",
            >= 12 => "Bon travail. Des efforts remarqués.",
            >= 10 => "Travail satisfaisant. Peut mieux faire.",
            >= 8 => "Travail insuffisant. Efforts à fournir.",
            _ => "Travail très insuffisant. Ressaisissez-vous."
        };
        
        // Ajout du commentaire sur le rang si disponible
        if (rank.HasValue && totalStudents > 0)
        {
            var percentile = (decimal)rank.Value / totalStudents * 100;
            if (percentile <= 10)
            {
                appreciation += " Parmi les meilleurs de la classe.";
            }
            else if (percentile <= 25)
            {
                appreciation += " Dans le premier quart de la classe.";
            }
        }
        
        return appreciation;
    }
}
