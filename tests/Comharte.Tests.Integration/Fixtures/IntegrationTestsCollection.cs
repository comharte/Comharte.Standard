namespace Comharte.Tests.Integration.Fixtures;

[CollectionDefinition(NAME)]
public class IntegrationTestsCollection
    : ICollectionFixture<MatrixServerFactory>
{
    public const string NAME = nameof(IntegrationTestsCollection);
}