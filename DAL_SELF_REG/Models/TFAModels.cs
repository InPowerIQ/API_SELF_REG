/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Kasi Priyanka V, Muthupandi K               10-APR-2023              		    Initial
Padmanaban R                     
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    #region Self Registration and New User TFA methods
    public class DtoTFALoginInModel : DtoBaseInModel
    {
        [OrchrRequired]
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "40")]
        public string? FirstName { get; set; }
        
        [OrchrRequired]
        [OrchrStringLength(100)]
        [AntiXssText("PIIDec", "40")]
        public string? LastName { get; set; }

        [OrchrRequired]
        [OrchrStringLength(100)]
        [Email("PIIDec", "60")]
        public string? Email { get; set; }

        [OrchrStringLength(100)]
        [PhoneNum("PIIDec", "20")]
        [OrchrRequired]
        public string? CellPhone { get; set; }
    }

    public class DtoTFAContactInfoInModel :DtoBaseInModel
    {
        [OrchrStringLength(15)]
        public string OutContInfo { get; set; }
    }

    
    public class DtoTFAContactInfoOutModel
    {
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(100)]
        public string? CellPhone { get; set; }
    }
   
    public class DtoTFASelAccessCodeInModel :DtoBaseInModel
    {
        [AntiXssText]
        [OrchrStringLength(1)]
        public string? ContactInfoType { get; set; }
        [Flag]
        [OrchrStringLength(1)]
        public string? ResendFlag { get; set; }

        [OrchrStringLength(80)]
        public string? TFASelRegAccCodeID{ get; set; }
    }
   
    public class DtoTFASelAccessCodeOutModel
    {
        public string? OutAccMsg { get; set; }
        
        public string TFASelRegAccCodeID { get; set; }
       
        public string? MaskedInfo { get; set; }   
    }
   
    public class DtoValAccCodeInModel :DtoBaseInModel
    {
        [OrchrStringLength(80)]
        public string TFASelRecAccCodeID { get; set; }
        [OrchrStringLength(6)]
        public string? AccessCode { get; set; }
    }
   
    public class DtoValAccCodeOutModel
    {
        [OrchrRequired]
        [StringLength(2000)]
        public string? ErrorMessage { get; set; }

        public string? ValAccOut { get; set; }

        public string? DirectTo { get; set; }     

    }

    # endregion 
    public class GetUserNameOutModel
    {
        public string? UserName { get; set; }
    }


}