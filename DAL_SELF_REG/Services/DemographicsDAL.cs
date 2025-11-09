/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB , Theo T                         10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.OracleConnectionServices;
using DAL_SELF_REG.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace DAL_SELF_REG.Services
{
    public class DemographicsDAL
    {
        #region Self Registration Demographics
        public string ManageMyDemographics(DtoManageMyDemographicsInModel dtoManageMyDemographicsInModel)
        {
            try
            {
                string encryptKey = "", message = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoManageMyDemographicsInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.MNG_MY_DEMOGRAPHICS, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoManageMyDemographicsInModel.Token;
                        oracle.oraCmd.Parameters.Add("P_FID_SSN", OracleDbType.Varchar2, 12).Value = dtoManageMyDemographicsInModel.SSN;
                        oracle.oraCmd.Parameters.Add("P_FIRST_NAME", OracleDbType.Varchar2, 40).Value = dtoManageMyDemographicsInModel.FirstName;
                        oracle.oraCmd.Parameters.Add("P_LAST_NAME", OracleDbType.Varchar2, 40).Value = dtoManageMyDemographicsInModel.LastName;
                        oracle.oraCmd.Parameters.Add("P_MIDDLE_INITIAL", OracleDbType.Varchar2, 10).Value = dtoManageMyDemographicsInModel.MiddleInitial;
                        oracle.oraCmd.Parameters.Add("P_SUFFIX", OracleDbType.Varchar2, 4).Value = dtoManageMyDemographicsInModel.Suffix;
                        oracle.oraCmd.Parameters.Add("P_BIRTH_DATE", OracleDbType.Date).Value = dtoManageMyDemographicsInModel.BirthDate;
                        oracle.oraCmd.Parameters.Add("P_GENDER", OracleDbType.Varchar2, 1).Value = dtoManageMyDemographicsInModel.Gender;
                        oracle.oraCmd.Parameters.Add("P_MARITAL_STATUS", OracleDbType.Varchar2, 12).Value = dtoManageMyDemographicsInModel.MaritalStatus;
                        oracle.oraCmd.Parameters.Add("P_ADDRESS1", OracleDbType.Varchar2, 60).Value = dtoManageMyDemographicsInModel.Address1;
                        oracle.oraCmd.Parameters.Add("P_ADDRESS2", OracleDbType.Varchar2, 60).Value = dtoManageMyDemographicsInModel.Address2;
                        oracle.oraCmd.Parameters.Add("P_CITY", OracleDbType.Varchar2, 30).Value = dtoManageMyDemographicsInModel.City;
                        oracle.oraCmd.Parameters.Add("P_STATE", OracleDbType.Varchar2, 2).Value = dtoManageMyDemographicsInModel.State;
                        oracle.oraCmd.Parameters.Add("P_ZIP", OracleDbType.Varchar2, 10).Value = dtoManageMyDemographicsInModel.Zip;
                        oracle.oraCmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2, 60).Value = dtoManageMyDemographicsInModel.Email;
                        oracle.oraCmd.Parameters.Add("P_HOME_PHONE", OracleDbType.Varchar2, 20).Value = dtoManageMyDemographicsInModel.HomePhone;
                        oracle.oraCmd.Parameters.Add("P_CELL_PHONE", OracleDbType.Varchar2, 20).Value = dtoManageMyDemographicsInModel.CellPhone;
                        oracle.oraCmd.Parameters.Add("P_WORK_PHONE", OracleDbType.Varchar2, 20).Value = dtoManageMyDemographicsInModel.WorkPhone;
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraCmd.ExecuteNonQuery();
                        message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    }
                }
                return new string(message);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageMyDemographicsInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoGetMyDemographicsOutModel> GetMyDemographics(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "", message = "";
                DtoGetMyDemographicsOutModel dtoGetMyDemographicsOutModel = new DtoGetMyDemographicsOutModel();

                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new(AESEncrypt.getPIIKeys(dtoBaseInModel.Token).browPubKey, dtoBaseInModel.Token))
                            {
                                oracle.oraCmd = new OracleCommand(Procedures.GET_MY_DEMOGRAPHICS, oracle.oraCon);
                                oracle.oraCmd.BindByName = true;
                                oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoBaseInModel.Token;
                                oracle.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracle.oraCmd.CommandTimeout = 0;
                                oracle.oraAdp = new OracleDataAdapter(oracle.oraCmd);
                                oracle.oraAdp.Fill(oracle.ds);
                                message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                                if (message == "SUCCESS")
                                {
                                    if (oracle.ds.Tables.Count > 0)
                                    {
                                        dtoGetMyDemographicsOutModel.SSN = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["fid_ssn"].ToString());
                                        dtoGetMyDemographicsOutModel.FirstName = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["first_name"].ToString());
                                        dtoGetMyDemographicsOutModel.LastName = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["last_name"].ToString());
                                        dtoGetMyDemographicsOutModel.MiddleInitial = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["middle_initial"].ToString());
                                        dtoGetMyDemographicsOutModel.Suffix = oracle.ds.Tables[0].Rows[0]["suffix"].ToString();
                                        dtoGetMyDemographicsOutModel.BirthDate = oracle.ds.Tables[0].Rows[0]["birth_date"] == DBNull.Value ? null : Convert.ToDateTime(oracle.ds.Tables[0].Rows[0]["birth_date"]);
                                        dtoGetMyDemographicsOutModel.Gender = oracle.ds.Tables[0].Rows[0]["gender"].ToString();
                                        dtoGetMyDemographicsOutModel.MaritalStatus = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["marital_status"].ToString());
                                        dtoGetMyDemographicsOutModel.Address1 = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["address1"].ToString());
                                        dtoGetMyDemographicsOutModel.Address2 = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["address2"].ToString());
                                        dtoGetMyDemographicsOutModel.City = oracle.ds.Tables[0].Rows[0]["city"].ToString();
                                        dtoGetMyDemographicsOutModel.State = oracle.ds.Tables[0].Rows[0]["state"].ToString();
                                        dtoGetMyDemographicsOutModel.Zip = oracle.ds.Tables[0].Rows[0]["zip"].ToString();
                                        dtoGetMyDemographicsOutModel.Email = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["email"].ToString());
                                        dtoGetMyDemographicsOutModel.HomePhone = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["home_phone"].ToString());
                                        dtoGetMyDemographicsOutModel.CellPhone = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["cell_phone"].ToString());
                                        dtoGetMyDemographicsOutModel.WorkPhone = pIIEncryption.ToPIIEnc(oracle.ds.Tables[0].Rows[0]["work_phone"].ToString());
                                        dtoGetMyDemographicsOutModel.HireDate = Convert.ToDateTime(oracle.ds.Tables[0].Rows[0]["hire_date"]);
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetMyDemographicsOutModel>(message, dtoGetMyDemographicsOutModel);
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
