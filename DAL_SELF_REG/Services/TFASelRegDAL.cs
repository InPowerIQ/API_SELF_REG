/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Kasi Priyanka V, Muthupandi K               10-APR-2023              		    Initial
Padmanaban R                     
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using Oracle.ManagedDataAccess.Client;
using System.Data;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.OracleConnectionServices;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.PII_Services;

namespace DAL_SELF_REG.Services
{
    public class TFASelRegDAL
    {
        #region Self Registration and New User TFA methods
        public Tuple<string, string> UserVerifiedlogin(DtoTFALoginInModel dtoTFALoginInModel)
        {
            try
            {
                string message = "", OutAttempt = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.SELF_REG_NEW_HIRE_VERIFY, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoTFALoginInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2, 60).Value = dtoTFALoginInModel.Email;
                    oracleDB.oraCmd.Parameters.Add("P_CELL_PHONE", OracleDbType.Varchar2, 20).Value = dtoTFALoginInModel.CellPhone;
                    oracleDB.oraCmd.Parameters.Add("P_FIRST_NAME", OracleDbType.Varchar2, 40).Value = dtoTFALoginInModel.FirstName;
                    oracleDB.oraCmd.Parameters.Add("P_LAST_NAME", OracleDbType.Varchar2, 40).Value = dtoTFALoginInModel.LastName;
                    oracleDB.oraCmd.Parameters.Add("P_OUT_ATTEMPT", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                    oracleDB.oraAdp.Fill(oracleDB.dt);
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    OutAttempt = oracleDB.oraCmd.Parameters["P_OUT_ATTEMPT"].Value.ToString();
                }
                return new Tuple<string, string>(message, OutAttempt);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoTFALoginInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFAContactInfoOutModel> GetTFAContactInfo(DtoTFAContactInfoInModel dtoTFAContactInfoInModel)
        {
            try
            {
                string message = "" , encryptKey = "";
                DtoTFAContactInfoOutModel dtoTFAContactInfoOutModels = new DtoTFAContactInfoOutModel();
                encryptKey = AESEncrypt.getEncryptKey(dtoTFAContactInfoInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoTFAContactInfoInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new(AESEncrypt.getPIIKeys(dtoTFAContactInfoInModel.Token).browPubKey, dtoTFAContactInfoInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_TFA_CONTACTS, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoTFAContactInfoInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_OUT_CONT_INFO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                                oracleDB.oraAdp.Fill(oracleDB.ds);
                                message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                                if (message == "SUCCESS")
                                {
                                    if (oracleDB.ds.Tables.Count > 0)
                                    {
                                        dtoTFAContactInfoOutModels.Email = pIIEncryption.ToPIIEnc(oracleDB.ds.Tables[0].Rows[0]["email"].ToString());
                                        dtoTFAContactInfoOutModels.CellPhone = pIIEncryption.ToPIIEnc(oracleDB.ds.Tables[0].Rows[0]["cell_phone"].ToString());
                                    }
                                    else
                                    {
                                        message = "UNAUTHORIZED";
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoTFAContactInfoOutModel>(message, dtoTFAContactInfoOutModels);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoTFAContactInfoInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFASelAccessCodeOutModel> SendTFASelAccCode(DtoTFASelAccessCodeInModel dtoTFASelAccessCodeInModel)
        {
            try
            {
                string message = "", OutMessage = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    DtoTFASelAccessCodeOutModel dtoTFASelAccessCodeOutModel = new DtoTFASelAccessCodeOutModel();
                    string encryptKey = AESEncrypt.getEncryptKey(dtoTFASelAccessCodeInModel.Token);
                    if (encryptKey != "")
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoTFASelAccessCodeInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.TFA_SEL_ACC_CODE, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoTFASelAccessCodeInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_INFO_TYPE", OracleDbType.Varchar2).Value = dtoTFASelAccessCodeInModel.ContactInfoType;
                            oracleDB.oraCmd.Parameters.Add("P_RESEND_FLAG", OracleDbType.Varchar2).Value = dtoTFASelAccessCodeInModel.ResendFlag;
                            oracleDB.oraCmd.Parameters.Add("P_TFA_SEL_REG_ACC_CODE_ID", OracleDbType.Varchar2).Value = dtoTFASelAccessCodeInModel.TFASelRegAccCodeID == null ? null : aesEncrypt.ToDec(dtoTFASelAccessCodeInModel.TFASelRegAccCodeID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_OUT_ACC_MSG", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.ds);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            OutMessage = oracleDB.oraCmd.Parameters["P_OUT_ACC_MSG"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.ds.Tables.Count > 0)
                                {
                                    dtoTFASelAccessCodeOutModel.TFASelRegAccCodeID = aesEncrypt.ToEnc(oracleDB.ds.Tables[0].Rows[0]["tfa_sel_reg_acc_code_id"].ToString());
                                    dtoTFASelAccessCodeOutModel.MaskedInfo = oracleDB.ds.Tables[0].Rows[0]["masked_info"].ToString();
                                    dtoTFASelAccessCodeOutModel.OutAccMsg = OutMessage;
                                }
                                else
                                {
                                    dtoTFASelAccessCodeOutModel.OutAccMsg = OutMessage;
                                }
                            }
                            else
                            {
                                message = "UNAUTHORIZED";
                                dtoTFASelAccessCodeOutModel.OutAccMsg = OutMessage;
                            }
                        }
                    }
                    else
                    {
                        message = "UNAUTHORIZED";
                    }
                    return new Tuple<string, DtoTFASelAccessCodeOutModel>(message, dtoTFASelAccessCodeOutModel);
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoTFASelAccessCodeInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoValAccCodeOutModel> ValTFASelAccCode(DtoValAccCodeInModel dtoValAccCodeInModel)
        {
            try
            {
                string message = "", outAttempt = "", valAccOut = "", directTo = "";
                DtoValAccCodeOutModel dtoValCodeOutModel = new DtoValAccCodeOutModel();
                using (OracleDB oracleDB = new OracleDB())
                {
                    string encryptKey = AESEncrypt.getEncryptKey(dtoValAccCodeInModel.Token);
                    if (encryptKey != "")
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoValAccCodeInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.VAL_SEL_TFA_ACC_CODE, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoValAccCodeInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TFA_SEL_REG_ACC_CODE_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoValAccCodeInModel.TFASelRecAccCodeID);
                            oracleDB.oraCmd.Parameters.Add("P_ACCESS_CODE", OracleDbType.Int64).Value = dtoValAccCodeInModel.AccessCode;
                            oracleDB.oraCmd.Parameters.Add("P_VAL_ACC_OUT", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_DIRECT_TO", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            valAccOut = oracleDB.oraCmd.Parameters["P_VAL_ACC_OUT"].Value.ToString();
                            directTo = oracleDB.oraCmd.Parameters["P_DIRECT_TO"].Value.ToString();
                            dtoValCodeOutModel.ErrorMessage = message;
                            dtoValCodeOutModel.ValAccOut = valAccOut;
                            dtoValCodeOutModel.DirectTo = directTo;
                        }
                    }
                    else
                    {
                        message = "UNAUTHORIZED";
                    }
                    return new Tuple<string, DtoValAccCodeOutModel>(message, dtoValCodeOutModel);
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoValAccCodeInModel.Token);
                return null;

            }
        }
        #endregion

        #region New user Registration and Forget password users
        public Tuple<string, string> NewUserVerification(DtoNewUserVerificationInModel dtoNewUserVerificationInModel)
        {
            string message = "", OutAttempt = "";
            try
            {
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.SELF_REG_USER_VERIFY, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoNewUserVerificationInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_FIRST_NAME", OracleDbType.Varchar2, 40).Value = dtoNewUserVerificationInModel.FirstName;
                    oracleDB.oraCmd.Parameters.Add("P_LAST_NAME", OracleDbType.Varchar2, 40).Value = dtoNewUserVerificationInModel.LastName;
                    oracleDB.oraCmd.Parameters.Add("P_DOB", OracleDbType.Date).Value = Convert.ToDateTime(dtoNewUserVerificationInModel.DOB);
                    oracleDB.oraCmd.Parameters.Add("P_SSN", OracleDbType.Varchar2, 20).Value = dtoNewUserVerificationInModel.SSN;
                    oracleDB.oraCmd.Parameters.Add("P_OUT_ATTEMPT", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                    oracleDB.oraAdp.Fill(oracleDB.dt);
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    OutAttempt = oracleDB.oraCmd.Parameters["P_OUT_ATTEMPT"].Value.ToString();
                }
                return new Tuple<string, string>(message, OutAttempt);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoNewUserVerificationInModel.Token);
                return null;
            }
        }

        public Tuple<string, GetUserNameOutModel> GetUserName(DtoBaseInModel dtoBaseInModel)
        {
            string message = "";
            GetUserNameOutModel getUserNameOutModel = new GetUserNameOutModel();
            try
            {
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.SEL_REG_GET_USERNAME, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                    oracleDB.oraAdp.Fill(oracleDB.ds);
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    if (message == "SUCCESS")
                    {
                        if (oracleDB.ds.Tables.Count > 0)
                        {
                            getUserNameOutModel.UserName = oracleDB.ds.Tables[0].Rows[0]["UserName"].ToString();
                        }
                    }
                    else
                    {
                        message = "UNAUTHORIZED";
                    }                        
                }
                return new Tuple<string, GetUserNameOutModel>(message, getUserNameOutModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion
    }
}