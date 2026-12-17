using EByahe.Application.Authorization;
using EByahe.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EByahe.Application.Controllers;

[ApiController, Route("api/admin/account-companies"), Authorize(Policy = AccountDirectoryAuthorization.Policy)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AccountCompaniesController(IPartnerDirectoryRepository partners) : ControllerBase
{
  [HttpGet]
  public async Task<IActionResult> List(CancellationToken ct) => Ok(await partners.CompaniesAsync(ct));

  [HttpGet("{id:guid}/account-ids")]
  public async Task<IActionResult> Accounts(Guid id, CancellationToken ct) =>
    Ok(await partners.CompanyAccountIdsAsync(id, ct));
}
