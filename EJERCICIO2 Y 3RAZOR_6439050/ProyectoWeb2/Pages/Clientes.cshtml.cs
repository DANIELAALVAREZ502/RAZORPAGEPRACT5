using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProyectoWeb2.Pages
{
    public class ClientesModel : PageModel
    {
        public string[] Clientes =
       {
            "Carlos",
            "María",
            "José",
            "Ana"
        };
        public void OnGet()
        {
        }
    }
}
