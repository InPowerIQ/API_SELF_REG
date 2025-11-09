
/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
MuthuPandi K                      10-Apr-2023              		        Initial 
MuthuPandi K                      26-Nov-2024                           Get JWT:Key value from EnvironmentVariable
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Extension;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_SELF_REG.JWT
{
    public class JWTRepository : IJWTRepository
    {
        private IHttpContextAccessor _httpContextAccessor { get; set; }
        private readonly IConfiguration _configuration;
        public JWTRepository(IConfiguration iconfiguration,
            IHttpContextAccessor httpContextAccessor)
        {
            this._configuration = iconfiguration;
            this._httpContextAccessor = httpContextAccessor;
        }

        public string GenerateToken(string? PortalSessionId, string browserDetailsFromReq, string encryptKey)
        {
            try
            {              

                string encryptedBrowserDetails = "";                
                string encryptedSessionID = "";

                string? sessionID = _httpContextAccessor?.HttpContext?.Request.Headers["AspSessionID"].FirstOrDefault();

                using (AESEncrypt aESEncrypt = new(encryptKey, "Token"))
                {
                    encryptedBrowserDetails = aESEncrypt.ToEnc(browserDetailsFromReq.ToString());
                    encryptedSessionID = aESEncrypt.ToEnc(sessionID.ToString());
                }
                // Else we generate JSON Web Token
                var TokenHandler = new JwtSecurityTokenHandler();
                var TokenKey = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));
                var issuer = _configuration["JWT:Issuer"];
                var audience = _configuration["JWT:Audience"];

                var TokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                      new Claim("Info1",PortalSessionId),
                      new Claim("Info2",encryptedBrowserDetails),
                      new Claim("Info3",encryptedSessionID),
                    }),
                    Audience = audience,
                    Issuer = issuer,
                    Expires = DateTime.UtcNow.AddMinutes(Convert.ToInt64(_configuration["TokenExpiryMinutes"])),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(TokenKey), SecurityAlgorithms.HmacSha256Signature)
                };
                var Token = TokenHandler.CreateToken(TokenDescriptor);
                return TokenHandler.WriteToken(Token);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForLogin(ex, PortalSessionId);                
                return null;
            }
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string Token, string portalSessionId)
        {
            try
            {
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));
                var audience = _configuration["JWT:Audience"];

                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero,

                };

                var tokenHandler = new JwtSecurityTokenHandler();

                var principal = tokenHandler.ValidateToken(Token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }
                return principal;
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForLogin(ex, portalSessionId);
                return null;
            }
        }

        //Verify the Token is Valid
        public bool VerifyValidToken(string token)
        {
            try
            {
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));
                var audience = _configuration["JWT:Audience"];               

                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero,
                };

                var tokenHandler = new JwtSecurityTokenHandler();

                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                if (jwtSecurityToken.ValidTo > DateTime.UtcNow)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        //Verify the Token is expired and it expied within 15mins
        public bool VerifyExpiredToken(string token)
        {
            try
            {
                var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT:Key"));
                var audience = _configuration["JWT:Audience"];
                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _configuration["JWT:Issuer"],
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero,

                };

                var tokenHandler = new JwtSecurityTokenHandler();

                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new SecurityTokenException("Invalid token");
                }

                if (jwtSecurityToken.ValidTo < DateTime.UtcNow)
                {
                    if (jwtSecurityToken.ValidTo.AddMinutes(Convert.ToInt64(_configuration["TokenExpiryValidUpto"])) < DateTime.UtcNow)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, token);
                return false;
            }
        }

       

    }
}
