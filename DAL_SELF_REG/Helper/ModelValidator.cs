/*------------------------------------------------------------------------------------------------------------------------------------------------------
        Who                        When                                     What 
------------------------------------------------------------------------------------------------------------------------------------------------------
    Suresh Kannan R             01-Dec-2023         Initial- AntiXSS validation for Text, Html Editor 
                                                    and Password requirement, SSN validation implemented.

    Suresh Kannan R             05-Dec-2023         PII Enc/Dec and IDOR Enc/Dec  implemented.

    Suresh Kannan R             06-Dec-2023         ZIP, Phone#, Email, Date, Gender, Flag Validation implemented.

    Suresh Kannan R             11-Dec-2023         Base Model Token changes.

    Suresh Kannan R             13-Dec-2023         String Length check after PIIDec changes.

    Theoderson T                18-Jan-2024         Implemented Log for validation failures and Added OrchrRequired and OrchrStringLength validations.
                                                    Also changed in SelfRegLogs.cs and Encode helper in Catch function to return exception.

    Theoderson T                18-Jan-2024         Added OrchrRange validation.

    Suresh Kannan R             12-Feb-2024         Added AntiXssESign Attribute

    Suresh Kannan R             06-Mar-2024         Error Log changes.

    Suresh Kannan R             16-Apr-2024         Changed password required attribute to include "." in regex check.

    Dinesh Kumar M              24-Apr-2024         Changed regex pattern for Password.

    Suresh Kannan R             27-Apr-2024         Changed regex pattern for phone number and Removed regex check for Email, SSN and Zip.

    Dinesh Kumar M              16-May-2024         Changed regex pattern for Email.

------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace DAL_SELF_REG.Helper
{
    [AttributeUsage(AttributeTargets.Property)]
    public class AntiXssTextAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public AntiXssTextAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string Value = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                   Value = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        Value = EncodeHelper.ToPIIDec(Value, strLength, validationContext);
                        if (Value == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the string exceeds the maximum limit. - ");
                        }
                    }
                    encodedValue = EncodeHelper.ToTextEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when text encoded. - ");
                    }
                    validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in AntiXssText : " + validationContext.DisplayName + " : " + value + ", Decrypted Value:  " + Value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }

    }

    [AttributeUsage(AttributeTargets.Property)]
    public class OrchrStringLengthAttribute : ValidationAttribute
    {
        private readonly int _maxLength;

        public OrchrStringLengthAttribute(int maxLength)
        {
            _maxLength = maxLength;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var length = 0;
            try
            {
                if (value != null)
                {
                    length = value.ToString().Length;
                    if (length > _maxLength)
                    {
                        throw new Exception("Length of the string exceeds the maximum limit. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName ;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in OrchrStringLength : " + validationContext.DisplayName + " : " + value + ", Length:" + length;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class OrchrDateTimeAttribute : ValidationAttribute
    {
        private readonly string? isRequiredField;

        public OrchrDateTimeAttribute(string? requiredField = null)
        {
            isRequiredField = requiredField;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value == null && isRequiredField == "Y")
                {
                    throw new Exception("Date Field is Required - ");
                }
                else
                {
                    DateTime date;
                    if (DateTime.TryParse(value.ToString(), out date))
                    {
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Date Field is not valid - ");
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in OrchrDateTime : " + validationContext.DisplayName + " : " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class OrchrRequiredAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value == null)
                {
                    throw new Exception("Required Field - ");
                }
                else
                {
                    return ValidationResult.Success;
                }
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in OrchrRequiredAttribute : " + validationContext.DisplayName + " : " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class AntiXssHtmlAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public AntiXssHtmlAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string Value = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                     Value = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        Value = EncodeHelper.ToPIIDec(Value, strLength, validationContext);
                        if (Value == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the string exceeds the maximum limit. - ");
                        }
                    }
                     encodedValue = EncodeHelper.ToHTMLEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when text encoded. - ");
                    }
                    validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in AntiXssHtml : " + validationContext.DisplayName + " : " + value + ", Decrypted Value:  " + Value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }

    }
    [AttributeUsage(AttributeTargets.Property)]
    public class PasswordReqAttribute : ValidationAttribute
    {
        private readonly string isEncDec;
        private readonly string strLength;
        public PasswordReqAttribute(string IsEncDec, string StrLength)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;

        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string password = "";
            var encodedValue = "";

            try
            {
                if (value != null)
                {
                     password = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        password = EncodeHelper.ToPIIDec(password, strLength, validationContext);
                        //password = EncodeHelper.ToPwdDec(password, strLength, validationContext);
                        if (password == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the password exceeds the maximum limit. - ");
                        }
                    }
                    if (IsPasswordValid(password))
                    {
                         encodedValue = EncodeHelper.ToTextEncoded(password);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered password is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered password is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Password : " + validationContext.DisplayName + " : " + value + ", Decrypted Value:  " + password + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
        private bool IsPasswordValid(string password)
        {
            const string expressionVal = "^[a-zA-Z0-9._!@#$*()+\\S-]{8,16}$";
            Regex regex = new Regex(expressionVal);

            return regex.IsMatch(password) &&
                    Regex.IsMatch(password, @"\d") &&
                    Regex.IsMatch(password, @"[a-z]") &&
                    Regex.IsMatch(password, @"[A-Z]") &&
                    Regex.IsMatch(password, @"[._!@#$*()+-]");
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class EmailAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public EmailAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string Email = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    Email = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        Email = EncodeHelper.ToPIIDec(Email, strLength, validationContext);
                        if (Email == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the Email exceeds the maximum limit. - ");
                        }
                    }
                    if (IsEmailValid(Email))
                    {
                        encodedValue = EncodeHelper.ToTextEncoded(Email);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered Email is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered Email is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Email : " + validationContext.DisplayName + " : " + value + ", Decrypted Value:  " + Email + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }

        private bool IsEmailValid(string email)
        {
            return true;
            //if (Regex.IsMatch(email, @"^[A-Za-z0-9.!#$%&'*+/=?^_`{|}~""\""-]+@[A-Za-z0-9-_]+(?:\.[A-Za-z0-9-]+)+$"))
            //{
            //    return true;
            //}
            //return false;
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class SSNAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public SSNAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string SSN = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                     SSN = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        SSN = EncodeHelper.ToPIIDec(SSN, strLength, validationContext);
                        if (SSN == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the SSN exceeds the maximum limit. - ");

                        }
                    }

                    if (IsSSNValid(SSN))
                    {
                        encodedValue = EncodeHelper.ToTextEncoded(SSN);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered SSN is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered SSN is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in SSN : " + validationContext.DisplayName + " : " + value + ", Decrypted Value:  " + SSN + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }

        private bool IsSSNValid(string SSN)
        {
            return true;
            //if (Regex.IsMatch(SSN, @"^\d{3}-\d{2}-\d{4}$") || Regex.IsMatch(SSN, @"^\d{9,9}$"))
            //{
            //    return true;
            //}
            //return false;
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class ZIPAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public ZIPAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string zipCode = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                     zipCode = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        zipCode = EncodeHelper.ToPIIDec(zipCode, strLength, validationContext);
                        if (zipCode == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the Zip Code exceeds the maximum limit. - ");
                        }
                    }
                    if (IsZIPValid(zipCode))
                    {
                        encodedValue = EncodeHelper.ToTextEncoded(zipCode);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered Zip Code is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered Zip Code is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in ZIP : " + validationContext.DisplayName + " : " + value + ", Decrypted Value:  " + zipCode + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
        private bool IsZIPValid(string zip)
        {
            return true;
            //if (Regex.IsMatch(zip, @"^\d{5}$") || Regex.IsMatch(zip, @"^\d{9}$"))
            //{
            //    return true;
            //}
            //return false;
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class FlagAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value != null)
                {
                    string flag = value.ToString();
                    if (flag == "Y" || flag == "N")
                    {
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered flag value is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Flag : " + validationContext.DisplayName + " : " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }

        }
    }
    public class GenderAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value != null)
                {
                    string gender = value.ToString();
                    if (gender.Equals("M", StringComparison.OrdinalIgnoreCase) || gender.Equals("F", StringComparison.OrdinalIgnoreCase))
                    {
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered gender value is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Gender : " + validationContext.DisplayName + " : " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class DateAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public DateAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                if (value != null)
                {
                    string Dateval = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        Dateval = EncodeHelper.ToPIIDec(Dateval, null, validationContext);
                        if (Dateval == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the Date exceeds the maximum limit. - ");
                        }
                    }
                    if (DateTime.TryParse(Dateval, out _))
                    {
                        var encodedValue = EncodeHelper.ToTextEncoded(Dateval);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered Date is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered Date is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Date : " + validationContext.DisplayName + " : " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }

        }
    }
    [AttributeUsage(AttributeTargets.Property)]
    public class PhoneNumAttribute : ValidationAttribute
    {
        private readonly string? isEncDec;
        private readonly string? strLength;
        public PhoneNumAttribute(string? IsEncDec = null, string? StrLength = null)
        {
            isEncDec = IsEncDec;
            strLength = StrLength;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string phoneNum = "";
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                     phoneNum = value.ToString();
                    if (isEncDec == "PIIDec")
                    {
                        phoneNum = EncodeHelper.ToPIIDec(phoneNum, strLength, validationContext);
                        if (phoneNum == "INVALID_STR_LENGTH")
                        {
                            throw new Exception("Length of the Phone Number exceeds the maximum limit. - ");
                        }
                    }
                    if (IsPhoneNumValid(phoneNum))
                    {
                         encodedValue = EncodeHelper.ToTextEncoded(phoneNum);
                        if (encodedValue == "INVALID_INPUT")
                        {
                            throw new Exception("Entered Phone Number is invalid when text encoded. - ");
                        }
                        validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                        return ValidationResult.Success;
                    }
                    else
                    {
                        throw new Exception("Entered Phone Number is invalid when regex checked. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in Phone number : " + validationContext.DisplayName + " : " + value + ", Decrypted Value:  " + phoneNum + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
        private bool IsPhoneNumValid(string phoneNum)
        {
            // if (Regex.IsMatch(phoneNum, @"^\+?[0-9]{1,3}\s?[-.]\s?[(]?[0-9]{1,4}[)]?[-.\s]?[0-9]{1,4}[-.\s]?[0-9]{1,9}$") || Regex.IsMatch(phoneNum, @"^[6-9]\d{9}$"))
            if (Regex.IsMatch(phoneNum, @"^[0-9]{10}$"))
            {
                return true;
            }
            return false;
        }

    }
    [AttributeUsage(AttributeTargets.Property)]
    public class OrchrRangeAttribute : ValidationAttribute
    {
        private readonly int _minValue;
        private readonly int _maxValue;

        public OrchrRangeAttribute(int minValue, int maxValue)
        {
            _minValue = minValue;
            _maxValue = maxValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            try
            {
                var currentValue = (int)value;

                if (currentValue < _minValue || currentValue > _maxValue)
                    throw new Exception("The number entered is not in the range - ");

                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in OrchrRange : " + validationContext.DisplayName + " : " + value;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    public class ExceptionMessagesConcatenation
    {
        public string ConcatenateExceptionMessages(Exception ex)
        {
            string fullMessage = ex.Message;
            Exception innerEx = ex.InnerException;

            while (innerEx != null)
            {
                fullMessage += " --> " + innerEx.Message;
                innerEx = innerEx.InnerException;
            }

            return fullMessage;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class AntiXssESignAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var encodedValue = "";
            try
            {
                if (value != null)
                {
                    string Value = value.ToString();
                    encodedValue = EncodeHelper.ToESignEncoded(Value);
                    if (encodedValue == "INVALID_INPUT")
                    {
                        throw new Exception("Entered input is invalid when ESign encoded. - ");
                    }
                    validationContext.ObjectInstance.GetType().GetProperty(validationContext.MemberName)?.SetValue(validationContext.ObjectInstance, encodedValue);
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in AntiXssESign : " + validationContext.DisplayName + " : " + value + ", Encoded Value:  " + encodedValue;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class IDORStrLengthAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var length = 0;
            try
            {
                if (value != null)
                {
                    length = value.ToString().Length;
                    if (length > 32)
                    {
                        throw new Exception("Length of the string exceeds the maximum limit. - ");
                    }
                }
                return ValidationResult.Success;
            }
            catch (Exception ex)
            {
                ExceptionMessagesConcatenation cv = new ExceptionMessagesConcatenation();
                string customMessage = cv.ConcatenateExceptionMessages(ex) + validationContext.ObjectInstance + " - " + validationContext.DisplayName;
                Exception exception = new Exception(customMessage, ex);
                var dtoBaseInModel = validationContext.ObjectInstance as DtoBaseInModel;
                var token = dtoBaseInModel.Token.ToString();
                var portSessionID = dtoBaseInModel.PortSessionID.ToString();
                string requestedParameter = "Caught in IDORStrLength : " + validationContext.DisplayName + " = " + value + ", Length:" + length;
                var httpContext = validationContext.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
                var requestUrl = httpContext?.HttpContext?.Request?.Path.Value;
                string activityLogID = SelfRegLogs.AddLogForModelValidation(exception, token, portSessionID, validationContext, requestedParameter, requestUrl);
                return new ValidationResult(JsonConvert.SerializeObject(activityLogID));
            }
        }
    }
}
