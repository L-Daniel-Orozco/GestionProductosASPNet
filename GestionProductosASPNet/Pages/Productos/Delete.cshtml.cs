using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GestionProductosASPNet.Data;
using GestionProductosASPNet.Models;

namespace GestionProductosASPNet.Pages.Productos
{
    public class DeleteModel : PageModel
    {
        private readonly GestionProductosASPNet.Data.ProductoContext _context;

        public DeleteModel(GestionProductosASPNet.Data.ProductoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Producto Producto { get; set; } = default!;
        public string mensajeError { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id, bool? saveChangesError = false)
        {
            if (id == null)
            {
                return NotFound();
            }

            Producto = await _context.Producto
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.productoID == id);

            if (Producto == null)
            {
                return NotFound();
            }

            if (saveChangesError.GetValueOrDefault())
            {
                mensajeError = String.Format("Ocurrió un error al eliminar el producto con ID {ID}.", id);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Producto.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            try
            {
                _context.Producto.Remove(producto);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }
            catch (DbUpdateException ex)
            {
                return RedirectToAction("./Delete",
                                     new { id, saveChangesError = true });
            }
        }
    }
}
