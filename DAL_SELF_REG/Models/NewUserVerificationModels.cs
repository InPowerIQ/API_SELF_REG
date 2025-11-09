/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                                10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System;
using System.ComponentModel.DataAnnotations;


namespace DAL_SELF_REG.Models
{
    public class DtoNewUserVerificationInModel : DtoBaseInModel
    {
        [OrchrRequired]
        [OrchrStringLength(88)]
        [AntiXssText("PIIDec", "40")]
        public string? FirstName { get; set; }

        [OrchrRequired]
        [OrchrStringLength(88)]
        [AntiXssText("PIIDec", "40")]
        public string? LastName { get; set; }

        [OrchrRequired]
        [OrchrStringLength(88)]
        [Date("PIIDec", "20")]
        public string? DOB { get; set; }

        [OrchrRequired]
        [OrchrStringLength(88)]
        [AntiXssText("PIIDec", "20")]
        public string? SSN { get; set; }
    }
}
