/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                                10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace BAL_SELF_REG.Services
{
    public class PIIAPIKeyGenBAL : IPIIAPIKeyGenBAL
    {
        private PIIAPIKeyGenDAL pIIAPIKeyGenDAL;

        public PIIAPIKeyGenBAL()
        {
            pIIAPIKeyGenDAL = new PIIAPIKeyGenDAL();
        }
        #region PII Key Generation
        public Tuple<string, PIIAPIKeyOutModel> PiiApiKeyGen(PIIBrowKeyInModel pIIBrowKeyInModel)
        {
            try
            {
                return pIIAPIKeyGenDAL.PiiApiKeyGen(pIIBrowKeyInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, pIIBrowKeyInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
