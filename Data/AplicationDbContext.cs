
using CRUDCLIENTES.Models;
using Microsoft.EntityFrameworkCore;
namespace CRUDCLIENTES.Data

{
    public class AplicationDbContext: DbContext
    {
        public AplicationDbContext(DbContextOptions<AplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Carro> Carros { get; set; }
        public DbSet<Ventas> Ventas { get; set; }
    }
}
