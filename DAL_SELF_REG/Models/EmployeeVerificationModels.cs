/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    public class DtoSelfRegUrlVerificationInModel 
    {
        [OrchrStringLength(200)]
        public string? SelfRegInvHdrID { get; set; }        
    }
   
    public class DtoSelfRegUrlVerificationOutModel
    {   
        [StringLength(2000)]
        public string? ErrorMessage { get; set; }

        [StringLength(80)]
        public string? Status { get; set; }

        //[DataType(DataType.DateTime)]
        public string? URLExpiryDate { get; set; }
        
        [StringLength(80)]
        public string? Result { get; set; }

        [IDORStrLength]
        public string? TfaportsessionID { get; set; }

        [StringLength(4000)]
        public string? Token { get; set; }

        [Required]
        [StringLength(500)]
        public string? EncryptKey { get; set; }

        [StringLength(20)]
        public string? InviteType { get; set; }

        [StringLength(20)]
        public string? IDType { get; set; }
    }

    public class DtoMNGSelfRegTokenInModel
    {
        [OrchrStringLength(4000)]
        public string? Token { get; set; }

        [IDORStrLength]
        public string? TfaportsessionID { get; set; }        

    }
} 
