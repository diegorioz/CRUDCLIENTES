using System.ComponentModel.DataAnnotations;

namespace CRUDCLIENTES.Models
{
    public class Carro
    {
        [Key]
        public int Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public Decimal Precio { get; set; }
        public ICollection<Ventas>? Ventas { get; set; }

    }
}