using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using CoreWeb.Crypto;
using System.Security.Principal;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using System;
using System.Text;
using System.Text.Json;

namespace CoreWeb.Authentication
{
    public class ApiKeyAuthHandler : AuthenticationHandler<ApiKeyAuthOpts>
    {
        private APIKeyProvider apiKeyProvider;
        public ApiKeyAuthHandler(IOptionsMonitor<ApiKeyAuthOpts> options, ILoggerFactory logger, UrlEncoder encoder, APIKeyProvider apiKeyProvider)
                : base(options, logger, encoder)
        {
            this.apiKeyProvider = apiKeyProvider;
        }
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
                try {
                    var APIKey = Context.Request.Headers["APIKey"];
                    var encrypted_buff = Convert.FromBase64String(APIKey);
                    var DecryptedAPIKey = apiKeyProvider.DecryptData(encrypted_buff);
                    SignedKeyData signedData = JsonSerializer.Deserialize<SignedKeyData>(Encoding.ASCII.GetString(DecryptedAPIKey));
                    if(signedData.expiresAt.HasValue)
                    {
                        DateTime expireTime = DateTime.FromFileTimeUtc(signedData.expiresAt.Value);
                        if(DateTime.Now > expireTime)
                        {
                            return Task.FromResult(AuthenticateResult.Fail("Expired Token"));
                        }
                    }
                    var identity = new GenericIdentity("API");
                    identity.AddClaim(new System.Security.Claims.Claim("Origin", "Api"));

                    foreach (var role in signedData.roles)
                    {
                        identity.AddClaim(new System.Security.Claims.Claim("role", role));
                    }

                    var principal = new GenericPrincipal(identity, new[] { signedData.name });

                    var ticket = new AuthenticationTicket(principal, new AuthenticationProperties(), Scheme.Name);
                    return Task.FromResult(AuthenticateResult.Success(ticket));
                }
                 catch(System.Exception e)
                {
                    return Task.FromResult(AuthenticateResult.Fail("Invalid APIKey"));
                }
        }
    }
}
