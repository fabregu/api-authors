using autores_api.Entidades;
using Microsoft.EntityFrameworkCore;

namespace autores_api
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }

        public DbSet<Autor>Autores { get; set; }
    }
}