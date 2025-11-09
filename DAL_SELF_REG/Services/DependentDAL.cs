/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System.Collections.ObjectModel;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.OracleConnectionServices;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.PII_Services;

namespace DAL_SELF_REG.Services
{
    public class DependentDAL
    {
        #region Self Registration Dependents
        public Tuple<string, IEnumerable<DtoGetMyDependentsOutModel>> GetMyDependents(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                ICollection<DtoGetMyDependentsOutModel> getGetMyDependents = new Collection<DtoGetMyDependentsOutModel>();

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new(AESEncrypt.getPIIKeys(dtoBaseInModel.Token).browPubKey, dtoBaseInModel.Token))
                            {
                                oracle.oraCmd = new OracleCommand(Procedures.GET_MY_DEPENDENTS, oracle.oraCon);
                                oracle.oraCmd.BindByName = true;
                                oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoBaseInModel.Token;
                                oracle.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracle.oraCmd.CommandTimeout = 0;
                                oracle.oraAdp = new OracleDataAdapter(oracle.oraCmd);
                                oracle.oraAdp.Fill(oracle.dt);
                                message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                                if (message == "SUCCESS")
                                {
                                    if (oracle.dt.Rows.Count > 0)
                                    {
                                        getGetMyDependents = (from DataRow dr in oracle.dt.Rows
                                                              select new DtoGetMyDependentsOutModel()
                                                              {
                                                                  SelfRegDepID = dr["self_reg_dep_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["self_reg_dep_id"].ToString()),
                                                                  RelationTypeID = dr["rel_typ_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["rel_typ_id"].ToString()),
                                                                  RelationDesc = dr["rel_desc"] == DBNull.Value ? null : dr["rel_desc"].ToString(),
                                                                  DepSSN = dr["dep_ssn"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["dep_ssn"].ToString()),
                                                                  FirstName = dr["first_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["first_name"].ToString()),
                                                                  LastName = dr["last_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["last_name"].ToString()),
                                                                  MiddleInitial = dr["middle_initial"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["middle_initial"].ToString()),
                                                                  Suffix = dr["suffix"] == DBNull.Value ? "" : dr["suffix"].ToString(),
                                                                  BirthDate = dr["birth_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["birth_date"]),
                                                                  Gender = dr["gender"] == DBNull.Value ? null : dr["gender"].ToString(),
                                                              }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetMyDependentsOutModel>>(message, getGetMyDependents);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public string ManageMyDependents(DtoManageMyDependentsInModel dtoManageMyDependentsInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoManageMyDependentsInModel.Token);

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoManageMyDependentsInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.MNG_MY_DEPENDENTS, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoManageMyDependentsInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2, 10).Value = dtoManageMyDependentsInModel.Mode;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_DEP_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoManageMyDependentsInModel.SelfRegDepID);
                            oracle.oraCmd.Parameters.Add("P_DEP_SSN", OracleDbType.Varchar2, 12).Value = dtoManageMyDependentsInModel.DepSSN;
                            oracle.oraCmd.Parameters.Add("P_FIRST_NAME", OracleDbType.Varchar2, 40).Value = dtoManageMyDependentsInModel.FirstName;
                            oracle.oraCmd.Parameters.Add("P_LAST_NAME", OracleDbType.Varchar2, 40).Value = dtoManageMyDependentsInModel.LastName;
                            oracle.oraCmd.Parameters.Add("P_MIDDLE_INITIAL", OracleDbType.Varchar2, 10).Value = dtoManageMyDependentsInModel.MiddleInitial;
                            oracle.oraCmd.Parameters.Add("P_SUFFIX", OracleDbType.Varchar2, 4).Value = dtoManageMyDependentsInModel.Suffix;
                            oracle.oraCmd.Parameters.Add("P_BIRTH_DATE", OracleDbType.Date).Value = dtoManageMyDependentsInModel.BirthDate;
                            oracle.oraCmd.Parameters.Add("P_GENDER", OracleDbType.Varchar2, 1).Value = dtoManageMyDependentsInModel.Gender;
                            oracle.oraCmd.Parameters.Add("P_REL_TYP_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoManageMyDependentsInModel.RelationTypeID);
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return new string(message);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageMyDependentsInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
