using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.Context;
using MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Context;
using Microsoft.EntityFrameworkCore;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Helpers;

public static class InMemoryDatabaseHelper
{
    public static ApplicationMemoryContextTest GetContext(string databaseName)
    {
        var dbContextOptions = new DbContextOptionsBuilder<ApplicationMemoryContext>().Options;
        return new ApplicationMemoryContextTest(dbContextOptions, databaseName);
    }
}
