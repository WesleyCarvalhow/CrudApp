using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CrudAppApi.Data
{
    public class AplicacaoContextFactory : IDesignTimeDbContextFactory<AplicacaoContext>
    {
        public AplicacaoContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AplicacaoContext>();
            optionsBuilder.UseSqlite("Data Source=produtos.db");

            return new AplicacaoContext(optionsBuilder.Options);
        }
    }
}
