/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
SelfRegStepperController.cs             ISelfRegStepperBAL.cs           SelfRegStepperBAL.cs            SelfRegStepperDAL.cs	        SelfRegStepperModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_SELF_REG.Services;
using Microsoft.AspNetCore.Mvc;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.Extension;
using Microsoft.AspNetCore.Authorization;

namespace API_SELF_REG.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SelfRegStepperController : ControllerBase
    {
        private readonly ISelfRegStepperBAL _selfRegStepperBAL;

        public SelfRegStepperController(ISelfRegStepperBAL ApproveService)
        {
            _selfRegStepperBAL = ApproveService;
        }

        [HttpPost("GetSelfRegStepper")]
        public IActionResult GetSelfRegStepper([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getSelfRegStepperResponse = _selfRegStepperBAL.GetSelfRegStepper(dtoBaseInModel);
                if (getSelfRegStepperResponse != null)
                {
                    if (getSelfRegStepperResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSelfRegStepperResponse.Item2);
                        return Ok(getSelfRegStepperResponse.Item2);                                                 // returns 200
                    }
                    else if (getSelfRegStepperResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSelfRegStepperResponse.Item1);   // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }

        [HttpPost("SelfRegEmpSubmit")]
        public IActionResult SelfRegEmpSubmit(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var selfRegEmpSubmitResponse = _selfRegStepperBAL.SelfRegEmpSubmit(dtoBaseInModel);
                if (selfRegEmpSubmitResponse != null)
                {
                    if (selfRegEmpSubmitResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(selfRegEmpSubmitResponse.Item2);
                        return Ok(selfRegEmpSubmitResponse.Item2);                                                  // returns 200
                    }
                    else if (selfRegEmpSubmitResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, selfRegEmpSubmitResponse.Item1);    // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }

        [HttpPost("ManageSelfRegSubmit")]
        public IActionResult ManageSelfRegSubmit(DtoManageSelfRegSubmitInModel dtoManageSelfRegSubmitInModel)
        {
            try
            {
                var manageSelfRegSubmitResponse = _selfRegStepperBAL.ManageSelfRegSubmit(dtoManageSelfRegSubmitInModel);
                if (manageSelfRegSubmitResponse != null)
                {
                    if (manageSelfRegSubmitResponse == "SUCCESS")
                    {
                        return Ok(manageSelfRegSubmitResponse);                                                     // returns 200
                    }
                    else if (manageSelfRegSubmitResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageSelfRegSubmitResponse);       // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }   
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageSelfRegSubmitInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }

        [HttpPost("GetGroupLogo")]
        public IActionResult GetGroupLogo(DtoBaseInModel dtoGetGroupLogoInModel)
        {
            try
            {
                var getGroupLogoResponse = _selfRegStepperBAL.GetGroupLogo(dtoGetGroupLogoInModel);
                if (getGroupLogoResponse != null)
                {
                    if (getGroupLogoResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getGroupLogoResponse.Item2);
                        return Ok(getGroupLogoResponse.Item2);                                                      // returns 200
                    }
                    else if (getGroupLogoResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getGroupLogoResponse.Item1);        // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetGroupLogoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }
    }
}
