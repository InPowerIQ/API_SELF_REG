/* --------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                         When What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Theo T, Santhosh S, MuthuPandi K            10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Models;

namespace BAL_SELF_REG.Services
{
    public interface ICustomFormsBAL
    {
        Tuple<string, GetCustomFormsOutModel> GetCustomForms(GetCustomFormInModel getCustomFormInModel);
        string GetSaveUpdateAnswer(SaveCustomFormsInModel saveCustomFormsInModel);
        Tuple<string, string> GetAutoSaveUpdateAnswer(SaveAutoCFInModel saveCustomFormsInModel);
    }
}
