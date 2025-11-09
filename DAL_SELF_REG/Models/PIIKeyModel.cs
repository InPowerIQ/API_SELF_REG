/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                                10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_SELF_REG.Models
{
    public class PIIBrowKeyInModel : DtoBaseInModel
    {
        [OrchrStringLength(300)]
        public string? BrowPubKey { get; set; }
    }
    public class PIIAPIKeyOutModel
    {
        [StringLength(300)]
        public string? ApiPubKey { get; set; }
    }
}
