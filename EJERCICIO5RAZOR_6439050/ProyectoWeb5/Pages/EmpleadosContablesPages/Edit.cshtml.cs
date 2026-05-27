using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb5.Models;
using ProyectoWeb5.Data;

namespace ProyectoWeb5.Pages.EmpleadosContablesPages;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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
        EmpleadosContables = empleadoscontables;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(EmpleadosContables).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmpleadosContablesExists(EmpleadosContables.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool EmpleadosContablesExists(int id)
    {
        return _context.EmpleadosContables.Any(e => e.Id == id);
    }
}
