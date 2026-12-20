using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace EByahe.Application.Extensions;

public static class KeycloakAuthenticationExtensions
{
  public static IServiceCollection AddKeycloakAuthentication(this IServiceCollection services,
    IConfiguration configuration, IHostEnvironment environment)
  {
    var authority = configuration["Keycloak:Authority"];
    var audience = configuration["Keycloak:Audience"];
    if (!Uri.TryCreate(authority, UriKind.Absolute, out var issuer) || string.IsNullOrWhiteSpace(audience)
      || issuer.UserInfo.Length > 0 || issuer.Query.Length > 0 || issuer.Fragment.Length > 0)
      throw new InvalidOperationException("Configure Keycloak:Authority and Keycloak:Audience.");
    var localDevelopment = environment.IsDevelopment() && issuer.Scheme == Uri.UriSchemeHttp && issuer.IsLoopback;
    if (issuer.Scheme != Uri.UriSchemeHttps && !localDevelopment)
      throw new InvalidOperationException("Keycloak:Authority must use HTTPS, except for loopback HTTP in Development.");

    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    {
      options.Authority = authority.TrimEnd('/');
      options.Audience = audience;
      options.RequireHttpsMetadata = !localDevelopment;
      options.MapInboundClaims = false;
      options.IncludeErrorDetails = false;
      options.TokenValidationParameters = new TokenValidationParameters
      {
        ValidateIssuer = true, ValidIssuer = options.Authority, ValidateAudience = true,
        ValidateLifetime = true, ValidateIssuerSigningKey = true, RequireSignedTokens = true,
        RequireExpirationTime = true, ClockSkew = TimeSpan.FromSeconds(30)
      };
      options.Events = new JwtBearerEvents
      {
        OnMessageReceived = context =>
        {
          // Browser WebSocket/SSE APIs cannot set an Authorization header.
          if (context.Request.Path == "/api/live"
            && context.Request.Query.TryGetValue("access_token", out var token))
            context.Token = token;
          return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
          var subject = context.Principal?.FindFirst("sub")?.Value;
          if (string.IsNullOrWhiteSpace(subject) || subject.Length > 255 || subject != subject.Trim()
            || !string.Equals(context.Principal?.FindFirst("typ")?.Value, "Bearer", StringComparison.OrdinalIgnoreCase))
            context.Fail("A Keycloak access token with a valid subject is required.");
          return Task.CompletedTask;
        }
      };
    });
    services.AddAuthorization(options => {
      options.AddPolicy(EByahe.Application.Authorization.AccountDirectoryAuthorization.Policy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.AccountDirectoryAuthorization.HasAccess(context.User)));
        options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ConfirmBookingsPolicy,
          policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
            EByahe.Application.Authorization.PartnerPortalAuthorization.CanConfirmBookings(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ReadBookingsPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanReadBookings(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ReadTerminalsPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanReadTerminals(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.WriteTerminalsPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanWriteTerminals(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ReadTravelTimesPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context => EByahe.Application.Authorization.PartnerPortalAuthorization.CanReadTravelTimes(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.WriteTravelTimesPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context => EByahe.Application.Authorization.PartnerPortalAuthorization.CanWriteTravelTimes(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ReadScheduledTripsPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanReadScheduledTrips(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.WriteScheduledTripsPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanWriteScheduledTrips(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ReadBusesPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanReadBuses(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ReadHotelsPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanReadHotels(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ReadRoomsPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanReadRooms(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.WriteRoomsPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanWriteRooms(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.WriteHotelsPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanWriteHotels(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.WriteBusesPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanWriteBuses(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.CreateMembersPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanCreateMembers(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ReadMembersPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanReadMembers(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.ManageMembersPolicy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.CanManageMembers(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.PartnerPortalAuthorization.Policy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.PartnerPortalAuthorization.HasAccess(context.User)));
      options.AddPolicy(EByahe.Application.Authorization.BookingReadAuthorization.Policy,
        policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
          EByahe.Application.Authorization.BookingReadAuthorization.HasAccess(context.User)));
      options.AddPolicy(
      EByahe.Application.Authorization.PartnerApplicationReviewAuthorization.Policy,
      policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
        EByahe.Application.Authorization.PartnerApplicationReviewAuthorization.HasAccess(context.User)));
    });
    return services;
  }
}
