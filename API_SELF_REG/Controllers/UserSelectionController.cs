/*=======================================================================================================================================================================
---------------------------------------API Objects------------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			            Model                   
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
UserSelectionController.cs              IUserSelectionBAL.cs            UserSelectionBAL.cs             UserSelectionDAL.cs	            UserSelectionModels.cs  
                           
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
Vignesh AB                                  05-SEP-2023              		    Added GetI9AttachmentTypes new method for I9 attachment.           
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
    public class UserSelectionController : ControllerBase
    {
        private readonly IUserSelectionBAL _userSelectionBAL;

        public UserSelectionController(IUserSelectionBAL userSelectionBAL)
        {
            _userSelectionBAL = userSelectionBAL;
        }

        [HttpPost("GetState")]
        public IActionResult GetState(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getStateResponse = _userSelectionBAL.GetState(dtoBaseInModel);
                if (getStateResponse != null)
                {
                    if (getStateResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStateResponse.Item2);
                        return Ok(getStateResponse.Item2);                                                          // returns 200
                    }
                    else if (getStateResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStateResponse.Item1);            // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 

            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }

        [HttpPost("GetRelationshipTypes")]
        public IActionResult GetRelationshipTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var relationshipTypesResponse = _userSelectionBAL.GetRelationshipTypes(dtoBaseInModel);
                if (relationshipTypesResponse != null)
                {
                    if (relationshipTypesResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(relationshipTypesResponse.Item2);
                        return Ok(relationshipTypesResponse.Item2);                                                 // returns 200
                    }
                    else if (relationshipTypesResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, relationshipTypesResponse.Item1);   // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }

        [HttpPost("GetBeneficiaryPlans")]
        public IActionResult GetBeneficiaryPlans(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getBeneficiaryPlansResponse = _userSelectionBAL.GetBeneficiaryPlans(dtoBaseInModel);
                if (getBeneficiaryPlansResponse != null)
                {
                    if (getBeneficiaryPlansResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getBeneficiaryPlansResponse.Item2);
                        return Ok(getBeneficiaryPlansResponse.Item2);                                               // returns 200
                    }
                    else if (getBeneficiaryPlansResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getBeneficiaryPlansResponse.Item1); // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }

        [HttpPost("GetI9AttachmentTypes")]
        public IActionResult GetI9AttachmentTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getI9AttachmentTypesResponse = _userSelectionBAL.GetI9AttachmentTypes(dtoBaseInModel);
                if (getI9AttachmentTypesResponse != null)
                {
                    if (getI9AttachmentTypesResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getI9AttachmentTypesResponse.Item2);
                        return Ok(getI9AttachmentTypesResponse.Item2);                                                 // returns 200
                    }
                    else if (getI9AttachmentTypesResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getI9AttachmentTypesResponse.Item1);   // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500 
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);                                        // returns 500  
            }
        }

    }
}

