/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Padmanaban R                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    public class DtoSelfRegUserPasswordVerificationInModel : DtoBaseInModel
    {
        [OrchrRequired]
        [PasswordReq("PIIDec", "40")]
        public string? Password { get; set; }
    }
    public class DtoSelfRegUserPasswordVerificationOutModel
    {
        [StringLength(4000)]
        public string? Message { get; set; }
    }
    
    public class DtoSelfRegUserContactInfoInModel
    {
        [IDORStrLength]
        public string? SelfRegInvHdrID { get; set; }
        
        [OrchrStringLength(1)]        
        public string? MaskFlag { get; set; }
        
        public string? OutContInfo { get; set; }
    }
    
    public class DtoSelfRegUserContactInfoOutModel
    {
        [StringLength(60)]
        public string? Email { get; set; }
        
        [StringLength(20)]
        public string? Cell_Phone { get; set; }
    }
    public class DtoRefreshTokenInModel
    {
        [OrchrRequired]
        [OrchrStringLength(4000)]
        public string? token { get; set; }

        [OrchrRequired]
        [OrchrStringLength(25)]
        public string? portalSessionId { get; set; }
    }
}
