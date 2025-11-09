/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
Vignesh AB                                  05-SEP-2023              		    Added GetI9AttachmentTypes new method for I9 attachment.                      
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Models;
using System.Collections.ObjectModel;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.OracleConnectionServices;

namespace DAL_SELF_REG.Services
{
    public class UserSelectionDAL
    {
        public Tuple<string, IEnumerable<DtoStateOutModel>> GetState(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = "", message = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                ICollection<DtoStateOutModel> getState = new Collection<DtoStateOutModel>();

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_STATES, oracle.oraCon);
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
                                    getState = (from DataRow dr in oracle.dt.Rows
                                                select new DtoStateOutModel()
                                                {
                                                    StateID = dr["state_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["state_id"].ToString()),
                                                    StateName = dr["state_name"].ToString(),
                                                    StateCode = dr["state_code"].ToString(),
                                                }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoStateOutModel>>(message, getState);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoRelationshipTypesOutModel>> GetRelationshipTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                ICollection<DtoRelationshipTypesOutModel> getRelationshipTypes = new Collection<DtoRelationshipTypesOutModel>();

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_REL_TYPES, oracle.oraCon);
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
                                    getRelationshipTypes = (from DataRow dr in oracle.dt.Rows
                                                            select new DtoRelationshipTypesOutModel()
                                                            {
                                                                RelationTypeID = dr["rel_typ_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["rel_typ_id"].ToString()),
                                                                RelationCode = dr["rel_code"] == DBNull.Value ? null : dr["rel_code"].ToString(),
                                                                RelationDesc = dr["rel_desc"] == DBNull.Value ? null : dr["rel_desc"].ToString(),
                                                            }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoRelationshipTypesOutModel>>(message, getRelationshipTypes);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoGetBeneficiaryPlansOutModel>> GetBeneficiaryPlans(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                ICollection<DtoGetBeneficiaryPlansOutModel> getBeneficiaryPlans = new Collection<DtoGetBeneficiaryPlansOutModel>();

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_BENEFICIARY_PLANS, oracle.oraCon);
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
                                    getBeneficiaryPlans = (from DataRow dr in oracle.dt.Rows
                                                           select new DtoGetBeneficiaryPlansOutModel()
                                                           {
                                                               PlanID = dr["pln_id"].ToString() == "" ? null : objAESEncrypt.ToEnc(dr["pln_id"].ToString()),
                                                               PlanNumber = dr["pln_num"] == DBNull.Value ? null : dr["pln_num"].ToString(),
                                                               PlanDesc = dr["pln_desc"] == DBNull.Value ? null : dr["pln_desc"].ToString(),
                                                           }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetBeneficiaryPlansOutModel>>(message, getBeneficiaryPlans);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoGetI9AttachmentTypesOutModel>> GetI9AttachmentTypes(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                ICollection<DtoGetI9AttachmentTypesOutModel> getI9AttachmentTypes = new Collection<DtoGetI9AttachmentTypesOutModel>();

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_I9_ATTACHMENT_TYPES, oracle.oraCon);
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
                                    getI9AttachmentTypes = (from DataRow dr in oracle.dt.Rows
                                                            select new DtoGetI9AttachmentTypesOutModel()
                                                            {
                                                                SelfRegI9AttTypID = dr["self_reg_i9_att_typ_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["self_reg_i9_att_typ_id"].ToString()),
                                                                I9AttTypCode = dr["i9_att_typ_code"] == DBNull.Value ? null : dr["i9_att_typ_code"].ToString(),
                                                                I9AttDesc = dr["i9_att_desc"] == DBNull.Value ? null : dr["i9_att_desc"].ToString(),
                                                                ListType = dr["list_type"] == DBNull.Value ? null : dr["list_type"].ToString()
                                                            }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetI9AttachmentTypesOutModel>>(message, getI9AttachmentTypes);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }
    }
}
