/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K                                10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Models;
using Microsoft.AspNetCore.Hosting;

namespace BAL_SELF_REG.Services
{
    public interface ISelfRegTelerikReportBAL
    {              
        Tuple<string, DtoGetSelfRegReportOutModel> GetSelfRegReport(DtoGetSelfRegReportInModel dtoGetSelfRegReportInModel, IWebHostEnvironment _webHostEnvironment);
        Tuple<string, DtoGetReportOutModel> GetReport(DtoGetReportInModel dtoGetReportInModel, IWebHostEnvironment _webHostEnvironment);
    }
}
