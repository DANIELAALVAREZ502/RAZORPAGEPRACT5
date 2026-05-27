using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb5.Models;
using ProyectoWeb5.Data;

namespace ProyectoWeb5.Pages.EmpleadoDeveloperPages;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var empleadodeveloper = await _context.EmpleadoDeveloper.FindAsync(id);
        if (empleadodeveloper != null)
        {
            EmpleadoDeveloper = empleadodeveloper;
            _context.EmpleadoDeveloper.Remove(EmpleadoDeveloper);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
