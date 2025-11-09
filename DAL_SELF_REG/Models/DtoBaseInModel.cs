/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System.ComponentModel.DataAnnotations;

namespace DAL_SELF_REG.Models
{
    public class DtoBaseInModel
    {       
        [Required]
        [OrchrStringLength(80)]
        public string? PortSessionID { get; set; }

        [Required]
        [OrchrStringLength(4000)]
        public string? Token { get; set; }
    }
   
}
