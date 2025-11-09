/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                                10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_SELF_REG.Services
{
    #region PII Key Generation
    public interface IPIIAPIKeyGenBAL
    {
        Tuple<string, PIIAPIKeyOutModel> PiiApiKeyGen(PIIBrowKeyInModel pIIBrowKeyInModel);
    }
    #endregion
}
