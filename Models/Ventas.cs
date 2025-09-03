using System.ComponentModel.DataAnnotations;

namespace CRUDCLIENTES.Models
{
    public class Ventas
    {
        [Key]
        public int IdVenta { get; set; }
        public int Placa { get; set; }
        public int Documento { get; set; }
        public DateTime FechaVenta { get; set; }
        public Decimal Monto { get; set; }

        public Clientes? Clientes { get; set; }
        public Carro? Carros { get; set; }
    }
}