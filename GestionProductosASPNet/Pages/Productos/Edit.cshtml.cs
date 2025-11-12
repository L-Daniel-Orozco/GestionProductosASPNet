using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionProductosASPNet.Data;
using GestionProductosASPNet.Models;

namespace GestionProductosASPNet.Pages.Productos
{
    public class EditModel : PageModel
    {
        private readonly GestionProductosASPNet.Data.ProductoContext _context;

        public EditModel(GestionProductosASPNet.Data.ProductoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Producto Producto { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Producto = await _context.Producto.FindAsync(id);

            if (Producto == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var productoActualizar = await _context.Producto.FindAsync(id);

            if (productoActualizar == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Producto>(
                productoActualizar,
                "producto",
                p => p.nombre, p => p.precio, p => p.categoria))
            {
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            return Page();
        }

        private bool ProductoExists(int id)
        {
            return _context.Producto.Any(e => e.productoID == id);
        }
    }
}
