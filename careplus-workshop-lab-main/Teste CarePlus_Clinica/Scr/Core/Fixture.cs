using Xunit;

namespace CarePlusClinica.Core
{
    [CollectionDefinition("PlaywrightCollection", DisableParallelization = true)]
    public class PlaywrightCollection : ICollectionFixture<SetUpTearDown>
    {
        // Registra a collection e a fixture compartilhada no xUnit (Padrão V2_QAStudioCP).
        public static bool IsCollectionFixture =>
            typeof(ICollectionFixture<SetUpTearDown>).IsAssignableFrom(typeof(PlaywrightCollection));
    }
}
