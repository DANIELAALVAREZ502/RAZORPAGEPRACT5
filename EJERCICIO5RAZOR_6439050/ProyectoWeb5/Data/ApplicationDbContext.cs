using Microsoft.EntityFrameworkCore;
using ProyectoWeb5.Models;

namespace ProyectoWeb5.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext
        (DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Empleado> Empleado { get; set; }
        public DbSet<EmpleadosContables> EmpleadosContables { get; set; }
        public DbSet<EmpleadoDeveloper> EmpleadoDeveloper {  get; set; }
    }
}
