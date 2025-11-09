/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
CreatePasswordController.cs             ICreatePasswordBAL.cs           CreatePasswordBAL.cs            CreatePasswordDAL.cs	        CreatePasswordModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                    10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_SELF_REG.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;

namespace API_SELF_REG.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CreatePasswordController : ControllerBase
    {
        private readonly ICreatePasswordBAL _createPasswordBAL;
        private readonly IConfiguration _configuration;

        public CreatePasswordController(ICreatePasswordBAL createPasswordBAL, IConfiguration configuration)
        {
            _createPasswordBAL = createPasswordBAL;
            _configuration = configuration;
        }

        [HttpPost]
        [Route("ManageSelfRegPassword")]
        public IActionResult ManageSelfRegPassword(DtoManageSelfRegPasswordInModel dtoManageSelfRegPasswordInModel)
        {
            try
            {
                var manageSelfRegPasswordResponse = _createPasswordBAL.ManageSelfRegPassword(dtoManageSelfRegPasswordInModel, _configuration["SuccessLoginURL"]);
                if (manageSelfRegPasswordResponse != null)
                {
                    if (manageSelfRegPasswordResponse.Item1 == "SUCCESS")
                    {
                        return Ok(manageSelfRegPasswordResponse.Item2);                                                 // returns 200
                    }
                    else if (manageSelfRegPasswordResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageSelfRegPasswordResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageSelfRegPasswordInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                            // returns 500  
            }
        }        
    }
}
