/*                         
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
Thangadurai A                               27-sep-2024              		    Added SourceType column in DtoManageSelfRegPasswordOutModel for myORCHR app.             
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    public class DtoManageSelfRegPasswordInModel : DtoBaseInModel
    {
        [OrchrRequired]
        [PasswordReq ("PIIDec", "40")]
        public string? Password { get; set; }
    }
    public class DtoManageSelfRegPasswordOutModel
    {
        [StringLength(10)]
        public string? SourceType { get; set; }

        [StringLength(4000)]
        public string? URL { get; set; }
    }
}
