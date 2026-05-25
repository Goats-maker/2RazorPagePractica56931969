using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo3AspRazor6931969.Pages
{
    public class ClientesModel : PageModel
    {
        public string NombreVisitante { get; set; } = string.Empty;
        public string[] Clientes { get; set; } = Array.Empty<string>();
        public void OnGet()
        {
            NombreVisitante = "Jared";
            Clientes = new string[]
            {
                "Ana García",
                "Carlos López",
                "María Fernández",
                "Juan Martínez",
                "Laura Sánchez"
            };
        }
    }
}
