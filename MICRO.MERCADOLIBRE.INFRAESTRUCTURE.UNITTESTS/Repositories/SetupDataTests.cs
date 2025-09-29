using Xunit;

namespace MICRO.MERCADOLIBRE.INFRAESTRUCTURE.UNITTESTS.Repositories;

public class SetupDataTests : TheoryData<int, bool>
{
    public SetupDataTests()
    {
        Add(1, true);
        Add(50, false);
    }
}
