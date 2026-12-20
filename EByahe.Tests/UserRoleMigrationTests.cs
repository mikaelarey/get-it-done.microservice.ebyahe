using EByahe.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace EByahe.Tests;

public sealed class UserRoleMigrationTests
{
  [SqlServerFact]
  public async Task UpgradeSeedsRolesPreservesExistingUsersAndEnforcesTheRelation()
  {
    var databaseName = "Getitdone.EByahe.Tests.UserRoles." + Guid.NewGuid().ToString("N");
    var connection = new SqlConnectionStringBuilder {
      DataSource = Environment.GetEnvironmentVariable("EBYAHE_TEST_SQL_SERVER"), InitialCatalog = databaseName,
      IntegratedSecurity = true, TrustServerCertificate = true };
    await using var db = new EByaheDbContext(new DbContextOptionsBuilder<EByaheDbContext>().UseSqlServer(connection.ConnectionString).Options);
    db.Database.SetCommandTimeout(180);
    try
    {
      var migrations = db.Database.GetMigrations().ToArray();
      var index = Array.FindIndex(migrations, x => x.EndsWith("_NormalizeUserRoles", StringComparison.Ordinal));
      Assert.True(index > 0);
      var migrator = db.GetService<IMigrator>();
      await migrator.MigrateAsync(migrations[index - 1]);
      await db.Database.ExecuteSqlRawAsync("""
        INSERT INTO [RefUsers] ([Id],[ExternalUserId],[FirstName],[LastName],[Email],[CodeDecodeRole],[CreatedAtUtc])
        VALUES (NEWID(),N'role-normal',N'Normal',N'User',N'normal@test.invalid',1,SYSUTCDATETIME()),
               (NEWID(),N'role-admin',N'Admin',N'User',N'admin@test.invalid',2,SYSUTCDATETIME());
        """);
      await migrator.MigrateAsync();
      Assert.False(db.Database.HasPendingModelChanges());
      Assert.Equal(new[] { "Normal", "Administrator", "Partner" }, await db.CodeDecodeUserRoles.OrderBy(x => x.Code).Select(x => x.Decode).ToArrayAsync());
      Assert.Equal(new[] { 1, 2 }, await db.Database.SqlQueryRaw<int>(
        "SELECT [CodeDecodeUserRole] AS [Value] FROM [RefUsers] WHERE [ExternalUserId] IN (N'role-normal',N'role-admin') ORDER BY [ExternalUserId] DESC").ToArrayAsync());
      var invalid = await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlRawAsync(
        "UPDATE [RefUsers] SET [CodeDecodeUserRole] = 999 WHERE [ExternalUserId] = N'role-normal'"));
      Assert.Equal(547, invalid.Number);
      // Reapplying migration/seeding is safe and cannot duplicate roles.
      await migrator.MigrateAsync();
      Assert.Equal(3, await db.CodeDecodeUserRoles.CountAsync());
      await migrator.MigrateAsync(migrations[index - 1]);
      await migrator.MigrateAsync();
      Assert.Equal(new[] { 1, 2 }, await db.Database.SqlQueryRaw<int>(
        "SELECT [CodeDecodeUserRole] AS [Value] FROM [RefUsers] WHERE [ExternalUserId] IN (N'role-normal',N'role-admin') ORDER BY [ExternalUserId] DESC").ToArrayAsync());
    }
    finally
    {
      // The connection is constructed only from this generated disposable test database name.
      await db.Database.EnsureDeletedAsync();
    }
  }
}
