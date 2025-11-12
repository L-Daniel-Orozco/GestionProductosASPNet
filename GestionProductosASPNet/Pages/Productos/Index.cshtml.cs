using GestionProductosASPNet.Data;
using GestionProductosASPNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProductosASPNet.Pages.Productos
{
    public class IndexModel : PageModel
    {
        private readonly ProductoContext _context;

        public IndexModel(ProductoContext context)
        {
            _context = context;
        }
        public string filtradoActual { get; set; }
        public List<SelectListItem> listaCategorias { get; set; }

        public IList<Producto> Producto { get;set; } = default!;

        public async Task OnGetAsync(string categoriaFiltrado)
        {
            Producto = await _context.Producto.ToListAsync();
            listaCategorias = _context.Producto.Select(p =>
                                  new SelectListItem
                                  {
                                      Value = p.categoria,
                                      Text = p.categoria
                                  }).ToList();

            listaCategorias.Insert(0, new SelectListItem("<Todas>", ""));

            filtradoActual = categoriaFiltrado;

            IQueryable<Producto> productoIQ = from p in _context.Producto
                                             select p;
            if (!String.IsNullOrEmpty(categoriaFiltrado))
            {
                productoIQ = productoIQ.Where(p => p.categoria.ToUpper().Contains(categoriaFiltrado.ToUpper()));
            }

            Producto = await productoIQ.AsNoTracking().ToListAsync();

        }
    }
}
