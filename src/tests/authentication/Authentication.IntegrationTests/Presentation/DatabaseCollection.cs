namespace Authentication.IntegrationTests.Presentation
{
    using System;
    using Xunit;

    /// <summary>
    /// Defines the database collection for integration tests.
    /// 
    /// This class uses the [CollectionDefinition] attribute to group all integration tests
    /// that share the same in-memory database (ContextDB).
    /// 
    /// Purpose:
    /// - Ensures that all tests in this collection run SEQUENTIALLY (one by one)
    /// - Prevents concurrent access conflicts to the in-memory database
    /// - Allows tests to share the same database state
    /// - Avoids non-deterministic errors caused by parallel execution
    /// 
    /// Usage:
    /// To make a test class belong to this collection, use the attribute:
    /// [Collection("Database collection")]
    /// public class MyTestClass : BaseControllerTest { }
    /// 
    /// Notes:
    /// - The body of this class is intentionally empty
    /// - xUnit only needs the [CollectionDefinition] attribute to recognize the collection
    /// - Database initialization occurs in CustomWebApplicationFactory.SeedDatabase()
    /// - Cleanup occurs in DatabaseFixture.Dispose() when the collection finishes
    /// </summary>
    [CollectionDefinition("Database collection")]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        // Class body is intentionally empty - only defines metadata for xUnit
    }

    /// <summary>
    /// Fixture to initialize and manage the database for the collection.
    /// 
    /// This fixture is created once per collection and shared by all tests within it.
    /// It serves as a marker for xUnit to understand collection lifecycle management.
    /// </summary>
    public class DatabaseFixture : IDisposable
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseFixture"/> class.
        /// Called when the collection starts (before any tests run).
        /// </summary>
        public DatabaseFixture()
        {
            // Fixture just serves as a marker for the collection lifecycle.
            // Actual database seeding happens in BaseControllerTest.ctor
            // via CustomWebApplicationFactory.SeedDatabase()
        }

        /// <summary>
        /// Performs cleanup when the collection finishes (after all tests complete).
        /// Implements IDisposable pattern for proper resource management.
        /// </summary>
        public void Dispose()
        {
            // In-memory database automatically cleaned up by GC
            // Nothing to do here!
        }
    }
}