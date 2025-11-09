/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_SELF_REG.Services
{
    public interface IEmployeeVerificationBAL
    {
        IConfiguration Configuration { get; set; }
        IHttpContextAccessor CurrentHttpContext { get; set; }

        public Tuple<string,DtoSelfRegUrlVerificationOutModel> GetSelfRegUrlVerification(DtoSelfRegUrlVerificationInModel dtoSelfRegUrlVerificationInModel, string userAgentInfo ,string sessionsource,string aspSessionID);
        public string MNGSelfRegToken(DtoMNGSelfRegTokenInModel dtoMNGSelfRegTokenInModel);
    }
}
