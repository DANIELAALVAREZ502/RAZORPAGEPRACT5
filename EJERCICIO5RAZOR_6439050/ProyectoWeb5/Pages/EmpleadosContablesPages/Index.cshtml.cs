using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProyectoWeb5.Models;
using ProyectoWeb5.Data;

namespace ProyectoWeb5.Pages.EmpleadosContablesPages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<EmpleadosContables> EmpleadosContables { get; set; } = default!;

    public async Task OnGetAsync()
    {
        EmpleadosContables = await _context.EmpleadosContables.ToListAsync();
    }
}
