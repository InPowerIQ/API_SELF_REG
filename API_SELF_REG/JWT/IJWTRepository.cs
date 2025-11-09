/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
MuthuPandi K                      10-Apr-2023              		        Initial 
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System.Security.Claims;

namespace API_SELF_REG.JWT
{
    public interface IJWTRepository
    {
        string GenerateToken(string? PortalSessionId, string browserDetailsFromReq, string idSymSecretKey);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string Token, string portalSessionId);
        bool VerifyValidToken(string token);
        bool VerifyExpiredToken(string token);
       
    }
}