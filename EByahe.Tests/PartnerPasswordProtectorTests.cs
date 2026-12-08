using EByahe.Infrastructure.Messaging;
using Microsoft.Extensions.Configuration;

namespace EByahe.Tests;

public sealed class PartnerPasswordProtectorTests
{
  [Fact]
  public void TemporaryPasswordsSatisfyHostedRealmPolicyAndRemainBoundToTheirRequest()
  {
    var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> {
      ["PartnerMembers:PasswordEncryptionKey"] = Convert.ToBase64String(new byte[32]) }).Build();
    var protector = new PartnerPasswordProtector(configuration);
    for (var attempt = 0; attempt < 32; attempt++)
    {
      var password = protector.Generate();
      Assert.Equal(16, password.Length);
      Assert.Contains(password, char.IsUpper);
      Assert.Contains(password, char.IsLower);
      Assert.Contains(password, char.IsDigit);
      Assert.Contains(password, character => "!@#$%-_".Contains(character));
      var id = Guid.NewGuid();
      var encrypted = protector.Protect(id, password);
      Assert.Equal(password, protector.Unprotect(id, encrypted));
      Assert.ThrowsAny<System.Security.Cryptography.CryptographicException>(() => protector.Unprotect(Guid.NewGuid(), encrypted));
    }
  }
}
