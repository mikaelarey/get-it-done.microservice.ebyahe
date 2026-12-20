using System.Net;
using System.Net.Http.Json;
using EByahe.Domain.DataModels;
using EByahe.Domain.Models;

namespace EByahe.Tests;

public sealed partial class SqlServerDatabaseTests
{
  [SqlServerFact]
  public async Task AccountCompaniesReadDatabaseNamesAndDistinctOwnersAndActiveMembersWithAccountReadPermission()
  {
    await using var db = CreateDatabase();
    var partner = new Partner { Code = "COMPANY-A", DisplayName = "Alpha Company", OwnerUserId = "company-owner" };
    var other = new Partner { Code = "COMPANY-Z", DisplayName = "Zulu Company" };
    var owner = MembershipUser("company-owner"); var active = MembershipUser("active-member");
    var inactive = MembershipUser("inactive-member"); var unrelated = MembershipUser("unrelated-member");
    db.Partners.AddRange(partner, other); db.RefUsers.AddRange(owner, active, inactive, unrelated);
    db.PartnerUsers.AddRange(
      new PartnerUser { PartnerId = partner.Id, RefUserId = owner.Id, IsActive = true },
      new PartnerUser { PartnerId = partner.Id, RefUserId = active.Id, IsActive = true },
      new PartnerUser { PartnerId = partner.Id, RefUserId = inactive.Id, IsActive = false },
      new PartnerUser { PartnerId = other.Id, RefUserId = unrelated.Id, IsActive = true });
    await db.SaveChangesAsync();
    using var factory = new PartnerApiFactory(ConnectionString); using var client = factory.AuthenticatedClient();
    const string url = "/api/admin/account-companies";
    foreach (var roles in new[] { (false, false), (true, false), (false, true), (true, true) })
    {
      client.DefaultRequestHeaders.Authorization = new("Bearer", factory.Token(resourceAccess: new Dictionary<string, object> {
        ["get-it-done-web"] = new { roles = roles.Item1 ? new[] { "admin" } : [] },
        ["get-it-done-account-api"] = new { roles = roles.Item2 ? new[] { "account.read" } : [] }
      }));
      foreach (var path in new[] { url, $"{url}/{partner.Id}/account-ids" })
        Assert.Equal(roles.Item1 && roles.Item2 ? HttpStatusCode.OK : HttpStatusCode.Forbidden, (await client.GetAsync(path)).StatusCode);
    }
    using var optionsResponse = await client.GetAsync(url);
    Assert.True(optionsResponse.Headers.CacheControl!.NoStore);
    var options = (await optionsResponse.Content.ReadFromJsonAsync<PartnerCompanyOption[]>())!;
    Assert.Equal(new[] { "Alpha Company", "Zulu Company" }, options.Select(x => x.Name));
    Assert.Equal(partner.Id, options[0].Id);
    var ids = (await client.GetFromJsonAsync<string[]>($"{url}/{partner.Id}/account-ids"))!;
    Assert.Equal(new[] { "active-member", "company-owner" }, ids.Order().ToArray());
    Assert.Empty((await client.GetFromJsonAsync<string[]>($"{url}/{Guid.NewGuid()}/account-ids"))!);
    client.DefaultRequestHeaders.Authorization = null;
    Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(url)).StatusCode);
  }
}
