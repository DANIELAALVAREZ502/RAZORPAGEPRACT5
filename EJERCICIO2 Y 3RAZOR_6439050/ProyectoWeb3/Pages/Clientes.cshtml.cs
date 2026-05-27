using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProyectoWeb3.Pages
{
    public class ClientesModel : PageModel
    {
        public string[] Clientes =
        {
            "Carlos","Ana","Jose","Maria"
        };

        public void OnGet()
        {

        }
    }
}
