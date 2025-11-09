/*                          
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Theo T, Santhosh S, MuthuPandi K            10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Services;

namespace BAL_SELF_REG.Services
{
    public class CustomFormsBAL: ICustomFormsBAL
    {
        private CustomFormsDAL _customFormsDAL;

        public CustomFormsBAL()
        {
            _customFormsDAL = new CustomFormsDAL();
        }

        public Tuple<string, GetCustomFormsOutModel> GetCustomForms(GetCustomFormInModel getCustomFormInModel)
        {
            try
            {
                return _customFormsDAL.GetCustomForms(getCustomFormInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, getCustomFormInModel.Token);
                return null;
            }
        }
       

        public string GetSaveUpdateAnswer(SaveCustomFormsInModel saveCustomFormsInModel)
        {
            try
            {
                return _customFormsDAL.GetSaveUpdateAnswer(saveCustomFormsInModel);
            }
            catch (Exception ex)
            {
                 SelfRegLogs.AddLogForToken(ex, saveCustomFormsInModel.Token);
                return null;
            }
        }

        public Tuple<string, string> GetAutoSaveUpdateAnswer(SaveAutoCFInModel saveCustomFormsInModel)
        {
            try
            {
                return _customFormsDAL.GetAutoSaveUpdateAnswer(saveCustomFormsInModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, saveCustomFormsInModel.Token);
                return null;
            }
        }
    }
}
