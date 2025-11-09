/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
MuthuPandi K                        30-JUN-2023                         Initial.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

namespace DAL_SELF_REG.OracleConnectionServices
{
    public static class Procedures
    {
        public static string merge(string pkg, string sp) => pkg + "." + sp;

        #region ATTACHMENTS
        public static readonly string GET_INV_DTL_ATTACHMENTS = "SELFREGOWNER.SELF_REG_PKG.GET_INV_DTL_ATTACHMENTS";
        public static readonly string SELF_REG_UPLOAD_ATTACHMENT = "SELFREGOWNER.SELF_REG_PKG.SELF_REG_UPLOAD_ATTACHMENT";
        public static readonly string SELF_REG_DOWNLOAD_ATTACHMENT = "SELFREGOWNER.SELF_REG_PKG.SELF_REG_DOWNLOAD_ATTACHMENT";
        public static readonly string SELF_REG_UPD_ATT_DESC = "SELFREGOWNER.SELF_REG_PKG.SELF_REG_UPD_ATT_DESC";
        public static readonly string MNG_SEL_REG_DEL_ATT = "SELFREGOWNER.SELF_REG_PKG.MNG_SEL_REG_DEL_ATT";
        public static readonly string UPLOAD_I9_ATTACHMENT = "SELFREGOWNER.SELF_REG_PKG.UPLOAD_I9_ATTACHMENT";
        public static readonly string GET_I9_ATTACHMENTS = "SELFREGOWNER.SELF_REG_PKG.GET_I9_ATTACHMENTS";
        #endregion

        #region CREATE PASSWORD
        public static readonly string MNG_SEL_REG_USER_PWD = "SELFREGOWNER.SELF_REG_PKG.MNG_SEL_REG_USER_PWD";
        #endregion

        #region CUSTOM FORMS

        public static readonly string GET_CUST_FORM = "SELFREGOWNER.SELF_REG_PKG.GET_CUST_FORM";
        public static readonly string MNG_SEL_REG_CUS_FORM = "SELFREGOWNER.SELF_REG_PKG.MNG_SEL_REG_CUS_FORM";
        public static readonly string MNG_AUTO_SR_CF_FORM = "SELFREGOWNER.SELF_REG_PKG.MNG_AUTO_SR_CF_FORM";
        #endregion

        #region DEMOGRAPHICS
        public static readonly string MNG_MY_DEMOGRAPHICS = "SELFREGOWNER.SELF_REG_PKG.MNG_MY_DEMOGRAPHICS";
        public static readonly string GET_MY_DEMOGRAPHICS = "SELFREGOWNER.SELF_REG_PKG.GET_MY_DEMOGRAPHICS";
        #endregion

        #region DEPENDENTS
        public static readonly string GET_MY_DEPENDENTS = "SELFREGOWNER.SELF_REG_PKG.GET_MY_DEPENDENTS";
        public static readonly string MNG_MY_DEPENDENTS = "SELFREGOWNER.SELF_REG_PKG.MNG_MY_DEPENDENTS";
        #endregion

        #region LOGIN
        public static readonly string SEL_REG_USER_PWD_VER = "SELFREGOWNER.SELF_REG_PKG.SEL_REG_USER_PWD_VER";
        public static readonly string SELF_REG_PWD_RESET_REQ = "SELFREGOWNER.SELF_REG_PKG.SELF_REG_PWD_RESET_REQ";
        public static readonly string MNG_SEL_REG_REFRESH = "SELFREGOWNER.SELF_REG_PKG.MNG_SEL_REG_REFRESH";
        public static readonly string SELF_REG_TOKEN_STATUS = "SELFREGOWNER.SELF_REG_PKG.SEL_REG_TOKEN_STATUS";
        public static readonly string SELF_REG_VALIDATE_LOGOUT = "SELFREGOWNER.SELF_REG_PKG.SR_VALIDATE_LOGOUT";
        public static readonly string SELF_REG_PWD_SUC_MAIL = "SELFREGOWNER.SELF_REG_PKG.SR_PWD_SUC_MAIL";
        #endregion

        //For PII
        public static readonly string SET_PII_KEY_VALS = "SELFREGOWNER.SELF_REG_PKG.SET_PII_KEY_VALS";

        #region VERIFICATION
        public static readonly string SELF_REG_URL_VERIFY = "SELFREGOWNER.SELF_REG_PKG.SELF_REG_URL_VERIFY";
        public static readonly string SELF_REG_CREATE_TOKEN = "SELFREGOWNER.SELF_REG_PKG.SELF_REG_CREATE_TOKEN";
        #endregion

        #region Report
        public static readonly string GET_BLOB_PATH = "SELFREGOWNER.SELF_REG_PKG.GET_BLOB_PATH";
        public static readonly string CREATE_TRMT_BATID = "SELFREGOWNER.SELF_REG_PKG.CREATE_TRMT_BATID";
        #endregion

        #region Stepper
        public static readonly string GET_SR_STEPPER_INFO = "SELFREGOWNER.SELF_REG_PKG.GET_SR_STEPPER_INFO";
        public static readonly string GET_SR_EMP_VALIDATION = "SELFREGOWNER.SELF_REG_PKG.GET_SR_EMP_VALIDATION";
        public static readonly string MNG_SR_EMP_SUBMIT = "SELFREGOWNER.SELF_REG_PKG.MNG_SR_EMP_SUBMIT";
        public static readonly string SEL_REG_GET_LOGO_BLOB = "SELFREGOWNER.SELF_REG_PKG.SEL_REG_GET_LOGO_BLOB";
        #endregion

        #region TFA
        public static readonly string SELF_REG_NEW_HIRE_VERIFY = "SELFREGOWNER.SELF_REG_PKG.SELF_REG_NEW_HIRE_VERIFY";
        public static readonly string GET_TFA_CONTACTS = "SELFREGOWNER.SELF_REG_PKG.GET_TFA_CONTACTS";
        public static readonly string TFA_SEL_ACC_CODE = "SELFREGOWNER.SELF_REG_PKG.TFA_SEL_ACC_CODE";
        public static readonly string VAL_SEL_TFA_ACC_CODE = "SELFREGOWNER.SELF_REG_PKG.VAL_SEL_TFA_ACC_CODE";
        #endregion

        #region New User Registration and Forget password users

        public static readonly string SELF_REG_USER_VERIFY = "SELFREGOWNER.SELF_REG_PKG.SELF_REG_USER_VERIFY";
        public static readonly string SEL_REG_GET_USERNAME = "SELFREGOWNER.SELF_REG_PKG.SEL_REG_GET_USERNAME";

        #endregion

        #region USER SELECTION
        public static readonly string GET_STATES = "SELFREGOWNER.SELF_REG_PKG.GET_STATES";
        public static readonly string GET_BENEFICIARY_PLANS = "SELFREGOWNER.SELF_REG_PKG.GET_BENEFICIARY_PLANS";
        public static readonly string GET_REL_TYPES = "SELFREGOWNER.SELF_REG_PKG.GET_REL_TYPES";
        public static readonly string GET_I9_ATTACHMENT_TYPES = "SELFREGOWNER.SELF_REG_PKG.GET_I9_ATTACHMENT_TYPES";
        #endregion

        #region HTTPCONTEXTEXTENTIONS        
        public static readonly string SEL_REG_TOKEN_STATUS = "SELFREGOWNER.SELF_REG_PKG.SEL_REG_TOKEN_STATUS";

        #endregion

        #region SelfRegLogs        
        public static readonly string SR_TFA_LOG_VALS = "SELFREGOWNER.SELF_REG_PKG.SR_TFA_LOG_VALS";
        public static readonly string MNG_SEL_REG_ACT_LOGS = "SELFREGOWNER.SELF_REG_PKG.MNG_SEL_REG_ACT_LOGS";

        #endregion 

        #region ReportHandler        
        public static readonly string GET_BLOB_PATH_REPORT = "API_REPORTS_PKG.GET_BLOB_PATH";
        public static readonly string CREATE_TRMT_BATID_REPORT = "ECS.API_ADS_TRMT_PKG.CREATE_TRMT_BATID";

        #endregion

        #region ImageHandler        
        public static readonly string SELF_REG_GET_LOGO = "SELFREGOWNER.SELF_REG_PKG.SEL_REG_GET_LOGO";
        public static readonly string SELF_REG_GET_BLOB_DIR = "SELFREGOWNER.SELF_REG_PKG.GET_BLOB_DIR";

        #endregion
        #region GetReport        
        public static readonly string GET_REPORT_TYPE = "SELFREGOWNER.SELF_REG_PKG.GET_REPORT_TYPE";
        #endregion
    }
}
