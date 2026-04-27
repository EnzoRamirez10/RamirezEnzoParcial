using Microsoft.EntityFrameworkCore;
using RamirezEnzoParcial.Models;

namespace RamirezEnzoParcial.Data
{       
public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
    }
}
