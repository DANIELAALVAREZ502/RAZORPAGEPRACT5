using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb5.Models;
using ProyectoWeb5.Data;

namespace ProyectoWeb5.Pages.EmpleadoDeveloperPages;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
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
        EmpleadoDeveloper = empleadodeveloper;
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

        _context.Attach(EmpleadoDeveloper).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmpleadoDeveloperExists(EmpleadoDeveloper.Id))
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

    private bool EmpleadoDeveloperExists(int id)
    {
        return _context.EmpleadoDeveloper.Any(e => e.Id == id);
    }
}
