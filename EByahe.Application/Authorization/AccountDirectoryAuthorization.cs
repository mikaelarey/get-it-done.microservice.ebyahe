using System.Security.Claims;

namespace EByahe.Application.Authorization;

public static class AccountDirectoryAuthorization
{
  public const string Policy = "ReadAccountCompanies";
  public static bool HasAccess(ClaimsPrincipal user) =>
    PartnerApplicationReviewAuthorization.HasClientRole(user, "get-it-done-web", "admin")
    && PartnerApplicationReviewAuthorization.HasClientRole(user, "get-it-done-account-api", "account.read");
}
