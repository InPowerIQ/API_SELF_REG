/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
DependentController.cs                  IDependentBAL.cs                DependentBAL.cs                 DependentDAL.cs	                DependentModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_SELF_REG.Services;
using Microsoft.AspNetCore.Mvc;
using DAL_SELF_REG.Models;
using Microsoft.AspNetCore.Authorization;
using DAL_SELF_REG.Extension;

namespace API_SELF_REG.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DependentController : ControllerBase
    {
        private readonly IDependentBAL _dependentBAL;
        public DependentController(IDependentBAL dependentBAL)
        {
            _dependentBAL = dependentBAL;
        }
        #region Self Registration Dependents

        [HttpPost("GetMyDependents")]
        public IActionResult GetMyDependents(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getMyDependentsResponse = _dependentBAL.GetMyDependents(dtoBaseInModel);
                if (getMyDependentsResponse != null)
                {
                    if (getMyDependentsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMyDependentsResponse.Item2);
                        return Ok(getMyDependentsResponse.Item2);                                                   // returns 200
                    }
                    else if (getMyDependentsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMyDependentsResponse.Item1);     // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }

        [HttpPost("ManageMyDependents")]
        public IActionResult ManageMyDependents(DtoManageMyDependentsInModel dtoManageMyDependentsInModel)
        {
            try
            {
                var manageMyDependentsResponse = _dependentBAL.ManageMyDependents(dtoManageMyDependentsInModel);
                if (manageMyDependentsResponse != null)
                {
                    if (manageMyDependentsResponse == "SUCCESS")
                    {
                        return Ok(manageMyDependentsResponse);                                                      // returns 200
                    }
                    else if (manageMyDependentsResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageMyDependentsResponse);        // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageMyDependentsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }
        #endregion
    }
}
