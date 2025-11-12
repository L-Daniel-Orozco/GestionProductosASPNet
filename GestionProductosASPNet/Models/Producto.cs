using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GestionProductosASPNet.Models
{
    public class Producto
    {
        [Display(Name = "ID")]
        public int productoID { get; set; }
        [Display(Name = "Nombre")]
        public string nombre { get; set; }
        [Display(Name = "Precio")]
        public decimal precio { get; set; }
        [Display(Name = "Categoría")]
        [BindProperty]
        public string categoria { get; set; }
    }
}
