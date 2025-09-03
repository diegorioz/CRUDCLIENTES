using System.ComponentModel.DataAnnotations;

namespace CRUDCLIENTES.Models
{
    public class Clientes
    {
        [Key]
        public int Documento { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public ICollection<Ventas>? Ventas { get; set; }
    }
}