using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb5.Models;
using ProyectoWeb5.Data;

namespace ProyectoWeb5.Pages.EmpleadosContablesPages;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public EmpleadosContables EmpleadosContables { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var empleadoscontables = await _context.EmpleadosContables.FirstOrDefaultAsync(m => m.Id == id);
        if (empleadoscontables is null)
        {
            return NotFound();
        }
        else
        {
            EmpleadosContables = empleadoscontables;
        }

        return Page();
    }
}
