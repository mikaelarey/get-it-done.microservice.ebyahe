// Shared by the five API applications. Update through tools/sync-gateway-access.mjs.
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;

namespace GetItDone.Gateway;

public static class GatewayAccessExtensions
{
  public const string HeaderName = "X-GetItDone-Gateway-Key";
  private static readonly string[] Services = ["account", "main", "ebyahe", "payment", "notification"];

  public static bool RequiresGateway(IHostEnvironment environment) =>
    environment.IsEnvironment("UAT") || environment.IsProduction();

  // Run before forwarded headers: RemoteIpAddress must be the transport peer,
  // rather than an address supplied by a caller in X-Forwarded-For.
  public static IApplicationBuilder UseApiGatewayAccess(this IApplicationBuilder app,
    IHostEnvironment environment, IConfiguration configuration, string service)
  {
    if (!RequiresGateway(environment)) return app;
    var index = Array.IndexOf(Services, service);
    if (index < 0) throw new ArgumentException("Unknown gateway service.", nameof(service));
    var secret = configuration["Gateway:SharedSecret"] ?? "";
    if (secret.Length < 32 || secret.Length > 256 || secret.Any(char.IsControl))
      throw new InvalidOperationException("Configure the server-managed Gateway:SharedSecret before starting a UAT or Production API.");
    var expectedDigest = SHA256.HashData(Encoding.UTF8.GetBytes(secret));
    var host = environment.IsProduction() ? "api.getitdone.com.ph" : "api-uat.getitdone.com.ph";
    var port = (environment.IsProduction() ? 6101 : 5101) + index;
    return app.Use(async (context, next) =>
    {
      var peer = context.Connection.RemoteIpAddress;
      if (peer?.IsIPv4MappedToIPv6 == true) peer = peer.MapToIPv4();
      var supplied = context.Request.Headers[HeaderName];
      var valid = peer is not null && IPAddress.IsLoopback(peer)
        && context.Connection.LocalPort == port
        && string.Equals(context.Request.Host.Host, host, StringComparison.OrdinalIgnoreCase)
        && context.Request.Host.Port is null or 443
        && supplied.Count == 1 && supplied[0] is { Length: >= 32 and <= 256 } value
        && CryptographicOperations.FixedTimeEquals(expectedDigest, SHA256.HashData(Encoding.UTF8.GetBytes(value)));
      // This credential authenticates the proxy hop. Normal JWT/role checks
      // still run afterward; it never creates an authenticated user.
      context.Request.Headers.Remove(HeaderName);
      if (!valid)
      {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
      }
      await next(context);
    });
  }

  public static IServiceCollection AddGatewayOpenApi(this IServiceCollection services,
    IHostEnvironment environment, string service)
  {
    // Register last so generated server URLs cannot send Try it out requests
    // to a private loopback port or a retired public API hostname.
    services.AddOpenApi(options =>
    {
      options.AddDocumentTransformer((document, _, _) =>
      {
        if (environment.IsEnvironment("UAT"))
          document.Servers = [new OpenApiServer { Url = "/" + service }];
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
          Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT"
        };
        return Task.CompletedTask;
      });
      options.AddOperationTransformer((operation, context, _) =>
      {
        if (!context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any()
          && context.Description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>().Any())
          operation.Security = [new OpenApiSecurityRequirement
          {
            [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>()
          }];
        return Task.CompletedTask;
      });
    });
    return services;
  }
}
