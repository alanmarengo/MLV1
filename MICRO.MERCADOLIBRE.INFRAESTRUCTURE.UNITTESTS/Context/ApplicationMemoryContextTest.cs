using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Context;
using Microsoft.EntityFrameworkCore;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Context;

public class ApplicationMemoryContextTest(DbContextOptions<ApplicationMemoryContext> options, string databaseName) : ApplicationMemoryContext(options)
{
    private readonly string _databaseName = databaseName;
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseInMemoryDatabase(_databaseName, b => b.EnableNullChecks(false));
    }
}
