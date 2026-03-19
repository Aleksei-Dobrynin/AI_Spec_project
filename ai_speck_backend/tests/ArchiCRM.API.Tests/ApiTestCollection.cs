namespace ArchiCRM.API.Tests;

/// <summary>
/// Shared collection that ensures all API controller tests run sequentially
/// (since they share static TestAuthHandler state) and share one WebApplicationFactory.
/// </summary>
[CollectionDefinition("API")]
public class ApiTestCollection : ICollectionFixture<CustomWebApplicationFactory>;
