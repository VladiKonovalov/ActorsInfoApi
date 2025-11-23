using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace ActorIAPI.Authentication
{
    public class BearerTokenAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IConfiguration _configuration;

        public BearerTokenAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IConfiguration configuration)
            : base(options, logger, encoder)
        {
            _configuration = configuration;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // Skip authentication if Authorization header is missing
            if (!Request.Headers.ContainsKey("Authorization"))
            {
                return Task.FromResult(AuthenticateResult.Fail("Missing Authorization header"));
            }

            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization header format. Expected: Bearer <token>"));
            }

            var token = authHeader["Bearer ".Length..].Trim();

            if (string.IsNullOrEmpty(token))
            {
                return Task.FromResult(AuthenticateResult.Fail("Token is missing"));
            }

            try
            {
                // The OAuth provider returns opaque tokens, so we accept any non-empty token
                // In a production scenario, you would validate this token against the OAuth provider's introspection endpoint
                // For now, we'll accept any token that looks valid (non-empty and reasonable length)
                
                if (string.IsNullOrWhiteSpace(token) || token.Length < 10)
                {
                    return Task.FromResult(AuthenticateResult.Fail("Invalid token: token is too short or empty"));
                }

                // Create a simple claims identity for the opaque token
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, "authenticated_user"),
                    new Claim(ClaimTypes.Name, "User"),
                    new Claim("token_type", "opaque"),
                    new Claim("scope", "job.assignment.api")
                };
                
                var claimsIdentity = new ClaimsIdentity(claims, Scheme.Name);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                var ticket = new AuthenticationTicket(claimsPrincipal, Scheme.Name);
                return Task.FromResult(AuthenticateResult.Success(ticket));
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error validating token");
                return Task.FromResult(AuthenticateResult.Fail($"Token validation failed: {ex.Message}"));
            }
        }
    }

    public static class BearerTokenAuthenticationExtensions
    {
        public static AuthenticationBuilder AddCustomBearerToken(this AuthenticationBuilder builder, string scheme = "Bearer")
        {
            return builder.AddScheme<AuthenticationSchemeOptions, BearerTokenAuthenticationHandler>(
                scheme, options => { });
        }
    }
}

