using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using GestionProductosASPNet.Data;
using GestionProductosASPNet.Models;

namespace GestionProductosASPNet.Pages.Productos
{
    public class CreateModel : PageModel
    {
        private readonly GestionProductosASPNet.Data.ProductoContext _context;

        public CreateModel(GestionProductosASPNet.Data.ProductoContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Producto Producto { get; set; } = default!;
        public async Task<IActionResult> OnPostAsync()
        {
            var _producto = new Producto();

            if (await TryUpdateModelAsync<Producto>(
                _producto,
                "producto",
                p => p.nombre, p => p.precio, p => p.categoria))
            {
                _context.Producto.Add(_producto);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            return Page();
        }
    }
}
