using Microsoft.EntityFrameworkCore;
using Takara.Infrastructure.Data;

namespace Takara.API.Controllers;

[Microsoft.AspNetCore.Mvc.ApiController]
[Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
public class StudentsController : Microsoft.AspNetCore.Mvc.ControllerBase
{
    private readonly ApplicationDbContext _context;
    
    public StudentsController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Récupère la liste des élèves.
    /// Les données sont automatiquement filtrées par école (tenant).
    /// </summary>
    [Microsoft.AspNetCore.Mvc.HttpGet]
    public async Task<IActionResult> GetStudents(
        [Microsoft.AspNetCore.Mvc.FromQuery] string? search = null,
        [Microsoft.AspNetCore.Mvc.FromQuery] int? classroomId = null,
        [Microsoft.AspNetCore.Mvc.FromQuery] int page = 1,
        [Microsoft.AspNetCore.Mvc.FromQuery] int pageSize = 20)
    {
        var query = _context.Students
            .Include(s => s.Classroom)
            .AsQueryable();
        
        // Filtrage par recherche
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(s =>
                s.Matricule.ToLower().Contains(search) ||
                s.LastName.ToLower().Contains(search) ||
                s.FirstName.ToLower().Contains(search));
        }
        
        // Filtrage par classe
        if (classroomId.HasValue)
        {
            query = query.Where(s => s.ClassroomId == classroomId);
        }
        
        var totalCount = await query.CountAsync();
        
        var students = await query
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new
            {
                s.Id,
                s.Matricule,
                s.LastName,
                s.FirstName,
                s.DateOfBirth,
                s.Gender,
                s.PhotoUrl,
                s.Status,
                Classroom = s.Classroom != null ? new
                {
                    s.Classroom.Id,
                    s.Classroom.Name
                } : null
            })
            .ToListAsync();
        
        return Ok(new
        {
            data = students,
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        });
    }
    
    /// <summary>
    /// Récupère un élève par son ID.
    /// </summary>
    [Microsoft.AspNetCore.Mvc.HttpGet("{id}")]
    public async Task<IActionResult> GetStudent(int id)
    {
        var student = await _context.Students
            .Include(s => s.Classroom)
            .FirstOrDefaultAsync(s => s.Id == id);
        
        if (student == null)
            return NotFound(new { message = "Élève non trouvé" });
        
        return Ok(student);
    }
}
