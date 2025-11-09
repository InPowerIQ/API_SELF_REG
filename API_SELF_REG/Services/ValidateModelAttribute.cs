/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
MuthuPandi K                      09-Jun-2023              		        Initial 
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.Extension;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using DAL_SELF_REG.AES_Services;

namespace API_SELF_REG.Services
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var uniqueReqID = context.HttpContext.Request.Headers["UNIQUE-REQ-ID"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(uniqueReqID))
            {
                var controller = context.RouteData.Values["controller"].ToString();
                var method = context.RouteData.Values["action"].ToString();
                var dictionary = context.ActionArguments;
                string portSessionID = "";
                string token = "";
                string request = "";
                foreach (var key in dictionary.Keys)
                {
                    var dictionaryKey = dictionary[key];
                    var dictionaryJsonObject = JsonConvert.SerializeObject(dictionaryKey);
                    if (method != "GetSelfRegUrlVerification" && method != "Refresh")
                    {
                        var reqParam = JsonConvert.DeserializeObject<dynamic>(dictionaryJsonObject.ToString());
                        request = reqParam.ToString();
                        portSessionID = reqParam.PortSessionID;
                        token = reqParam.Token;
                    }
                    context.HttpContext.Items[uniqueReqID] = dictionaryJsonObject;
                }

                if (method != "GetSelfRegUrlVerification" && method != "Refresh")
                {
                    bool isValid = HttpContextExtentions.TokenVerifications(context.HttpContext, portSessionID, token);
                    if (!isValid)
                    {                        
                        string encryptKey = StaticValues.TokenList.FirstOrDefault(x => x.Key == token).Value;
                        string decryptedPortSessionId = String.Empty;
                        using (AESEncrypt aesEncrypt = new(encryptKey, token))
                        {
                            decryptedPortSessionId = aesEncrypt.ToDec(portSessionID);
                        }                        
                        int statusCode = 401;
                        string urlPath = "/api/" + controller + "/" + method;
                        var message = SelfRegLogs.AddSelRegActivity(urlPath, request, decryptedPortSessionId, token, statusCode,"");
                        if (message.Item1 != "SUCCESS")
                        {
                            SelfRegLogs.AddSelfRegTFALog(method, controller, "API_SELF_REG", "Problem in insert the request details in Self_reg_Active_User_Details table.", token, "");

                        }
                        context.Result = new ObjectResult(message.Item2)
                        {
                            StatusCode = 401
                        };
                        base.OnActionExecuting(context);
                        context.HttpContext.Items.Remove(uniqueReqID);
                    }
                }
            }
            else
            {
                context.Result = new UnauthorizedResult();
            }
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var uniqueReqID = context.HttpContext.Request.Headers["UNIQUE-REQ-ID"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(uniqueReqID))
            {
                if (!context.ModelState.IsValid)
                {
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
                base.OnActionExecuted(context);
                var controller = context.RouteData.Values["controller"].ToString();
                var method = context.RouteData.Values["action"].ToString();
                long statusCode = Convert.ToInt64((context.Result as IStatusCodeActionResult)?.StatusCode);
                string urlPath = "/api/" + controller + "/" + method;
                var dictionary = context.HttpContext.Items[uniqueReqID];
                var reqParam = JsonConvert.DeserializeObject<dynamic>(dictionary.ToString());
                string request = reqParam.ToString();
                context.HttpContext.Items.Remove(uniqueReqID);

                //For Login Call
                if (method == "GetSelfRegUrlVerification")
                {
                    var result = context.Result as ObjectResult;
                    var value = result.Value;
                    string resMessage = "";
                    var dicJsonObject = JsonConvert.SerializeObject(value);
                    var responseParams = JsonConvert.DeserializeObject<dynamic>(dicJsonObject.ToString());
                    if (statusCode == 200)               
                    {
                        
                        resMessage = responseParams.ErrorMessage;
                    }
                    else if (statusCode != 200)          
                    {
                        
                        resMessage = responseParams;
                    }
                    if (string.Equals(resMessage, "SUCCESS"))
                    {
                        string resToken = responseParams.Token;
                        string resPortalSessionID = responseParams.TfaportsessionID;
                        string encryptKey = StaticValues.TokenList.FirstOrDefault(x => x.Key == resToken).Value;                        
                        string decryptedPortSessionId = String.Empty;
                        using (AESEncrypt aesEncrypt = new(encryptKey, resToken))
                        {
                            decryptedPortSessionId = aesEncrypt.ToDec(resPortalSessionID);
                        }
                        var message = SelfRegLogs.AddSelRegActivity(urlPath, request, decryptedPortSessionId, resToken, statusCode,"");
                        if (message.Item1 != "SUCCESS")
                        {
                            SelfRegLogs.AddSelfRegTFALog(method, controller, "API_SELF_REG", "Problem in insert the Token details in Self_reg_Active_User_Details table.", resToken,"");
                                   
                        }
                    }
                }
                // For Refresh Token call
                else if (method == "Refresh")
                {
                    var result = context.Result as ObjectResult;
                    if (result != null)
                    {
                        string resToken = result.Value.ToString();
                        string portSessionID = reqParam.PortSessionID;
                        string decryptedPortSessionID = String.Empty;                        
                        string encryptKey = StaticValues.TokenList.FirstOrDefault(x => x.Key == resToken).Value;
                        using (AESEncrypt aesEncrypt = new(encryptKey, resToken))
                        {
                            decryptedPortSessionID = aesEncrypt.ToDec(portSessionID);
                        }
                        var message = SelfRegLogs.AddSelRegActivity(urlPath, request, decryptedPortSessionID, resToken, statusCode,"");
                        if (message.Item1 != "SUCCESS")
                        {
                            SelfRegLogs.AddSelfRegTFALog(method, controller, "API_SELF_REG", "Problem in insert the Token details in Self_reg_Active_User_Details table.", "", decryptedPortSessionID);
                        }
                    }
                }
                // For Logout call
                else if (method == "Logout" || method == "decrypt")
                {
                    return;
                }
                //For Common Call
                else
                {
                    string token = reqParam.Token;
                    string portSessionID = reqParam.PortSessionID;
                    dynamic dicJsonObject="";
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        string encryptKey = StaticValues.TokenList.FirstOrDefault(x => x.Key == token).Value;   
                        if (!string.IsNullOrWhiteSpace(encryptKey))
                        {
                            string decryptedPortSessionId = String.Empty;
                            using (AESEncrypt aesEncrypt = new(encryptKey, token))
                            {
                                decryptedPortSessionId = aesEncrypt.ToDec(portSessionID);
                            }
                            string errorMessage = "";
                            if (statusCode == 400 || statusCode == 406 || statusCode == 500)
                            {
                                var result = context.Result as ObjectResult;
                                if (result != null)
                                {
                                    if (statusCode == 400)
                                    {
                                        var value = result.Value;
                                        errorMessage = JsonConvert.SerializeObject(value);
                                    }
                                    else if (statusCode == 406 || statusCode == 500)
                                    {
                                        errorMessage = result.Value.ToString();
                                    }
                                }
                            }
                            var message = SelfRegLogs.AddSelRegActivity(urlPath, request, decryptedPortSessionId, token, statusCode, errorMessage);
                            if (message.Item1 != "SUCCESS")
                            {
                                SelfRegLogs.AddSelfRegTFALog(method, controller, "API_SELF_REG", "Problem in insert the Token details in Self_reg_Active_User_Details table.", token, "");
                            }
                            if (statusCode == 400)
                            {
                                context.Result = new ObjectResult(message.Item2)
                                {
                                    StatusCode = 400
                                };
                            }
                            else if (statusCode == 401)
                            {
                                context.Result = new ObjectResult(message.Item2)
                                {
                                    StatusCode = 401
                                };

                            }
                            else if (statusCode == 500)
                            {
                                context.Result = new ObjectResult(message.Item2)
                                {
                                    StatusCode = 500
                                };
                            }
                        }
                    }

                }
            }
            else
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }
}

