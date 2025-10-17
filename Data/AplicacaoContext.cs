using Microsoft.EntityFrameworkCore;
using CrudAppApi.Models;

namespace CrudAppApi.Data
{
    public class AplicacaoContext : DbContext
    {
        public AplicacaoContext(DbContextOptions<AplicacaoContext> options)
            : base(options) { }

        public DbSet<Produto> Produtos { get; set; }
    }
}
