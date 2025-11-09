/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
DemographicsController.cs               IDemographicsBAL.cs             DemographicsBAL.cs              DemographicsDAL.cs	            DemographicsModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB , Theo T                         10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using BAL_SELF_REG.Services;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_SELF_REG.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DemographicsController : ControllerBase
    {
        private readonly IDemographicsBAL _demographicsBAL;
        public DemographicsController(IDemographicsBAL DemographicsService)
        {
            _demographicsBAL = DemographicsService;
        }

        #region Self Registration Demographics

        [HttpPost("ManageMyDemographics")]
        public IActionResult ManageMyDemographics(DtoManageMyDemographicsInModel dtoManageMyDemographicsInModel)
        {
            try
            {
                var manageMyDemographicsResponse = _demographicsBAL.ManageMyDemographics(dtoManageMyDemographicsInModel);
                if (manageMyDemographicsResponse != null)
                {
                    if (manageMyDemographicsResponse == "SUCCESS")
                    {
                        return Ok(manageMyDemographicsResponse);                                                // returns 200
                    }
                    else if (manageMyDemographicsResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageMyDemographicsResponse);  // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                    // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageMyDemographicsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                    // returns 500  
            }
        }

        [HttpPost("GetMyDemographics")]
        public IActionResult GetMyDemographics(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var GetMyDemographicsResponse = _demographicsBAL.GetMyDemographics(dtoBaseInModel);
                if (GetMyDemographicsResponse != null)
                {
                    if (GetMyDemographicsResponse.Item1 == "SUCCESS")
                    {
                            TryValidateModel(GetMyDemographicsResponse.Item2);
                            return Ok(GetMyDemographicsResponse.Item2);                                             // returns 200
                    }
                    else if (GetMyDemographicsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, GetMyDemographicsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }
        #endregion
    }
}
