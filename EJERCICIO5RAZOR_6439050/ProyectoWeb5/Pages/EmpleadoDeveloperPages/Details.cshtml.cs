using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb5.Models;
using ProyectoWeb5.Data;

namespace ProyectoWeb5.Pages.EmpleadoDeveloperPages;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public EmpleadoDeveloper EmpleadoDeveloper { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var empleadodeveloper = await _context.EmpleadoDeveloper.FirstOrDefaultAsync(m => m.Id == id);
        if (empleadodeveloper is null)
        {
            return NotFound();
        }
        else
        {
            EmpleadoDeveloper = empleadodeveloper;
        }

        return Page();
    }
}
