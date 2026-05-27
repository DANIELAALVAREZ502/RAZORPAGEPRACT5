using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProyectoWeb1.Pages;

public class IndexModel : PageModel
{
    public List<string> visitantes = new List<string>();
    public List<string> visitantes2 = new List<string>();

    public string Fecha { get; set; }
    public string visitante { get; set; }
    public string visitante2 { get; set; }

    // EJERCICIO PRACTICO
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActual { get; set; }
    public int DiasFuncionando { get; set; }
    public void OnGet()
    {
        //card 1
        visitante = "3 DS B";
        Fecha = DateTime.Now.ToString();
        visitantes.Add("Matias");
        visitantes.Add("Micaela");
        visitantes.Add("Andres");
        visitantes.Add("Marta");
        //card2
        visitantes2.Add("Matias");
        visitantes2.Add("Micaela");
        visitantes2.Add("Andres");
        visitantes2.Add("Marta");
        
        // Fecha de creación de la página
        FechaCreacion = new DateTime(2026, 5, 22);

        // Fecha actual
        FechaActual = DateTime.Now;

        // Diferencia de días
        DiasFuncionando = (FechaActual - FechaCreacion).Days;
    }
}
