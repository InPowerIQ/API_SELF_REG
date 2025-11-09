/* --------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                         When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                                  10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using DAL_SELF_REG.Models;
using System.Collections.ObjectModel;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.OracleConnectionServices;
using DAL_SELF_REG.Helper;

namespace DAL_SELF_REG.Services
{
    public class SelfRegStepperDAL
    {
        public IHttpContextAccessor CurrentHttpContext { get; set; }
        public IConfiguration Configuration { get; set; }

        public SelfRegStepperDAL(IConfiguration Configuration)
        {
            this.Configuration = Configuration;
        }

        public Tuple<string, IEnumerable<DtoSelfRegStepperOutModel>> GetSelfRegStepper(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);

                ICollection<DtoSelfRegStepperOutModel> dtoSelfRegStepper = new Collection<DtoSelfRegStepperOutModel>();

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_SR_STEPPER_INFO, oracle.oraCon);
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
                                    dtoSelfRegStepper = (from DataRow dr in oracle.dt.Rows
                                                         select new DtoSelfRegStepperOutModel()
                                                         {
                                                             SelfRegFormTypCode = dr["self_reg_form_typ_code"].ToString(),
                                                             FormTypDesc = dr["form_typ_desc"].ToString(),
                                                             AttTypID = dr["att_typ_id"] == DBNull.Value ? null : Uri.EscapeDataString(objAESEncrypt.ToEnc(dr["att_typ_id"].ToString())),
                                                             CustomFormID = dr["cust_form_id"] == DBNull.Value ? null : Uri.EscapeDataString(objAESEncrypt.ToEnc(dr["cust_form_id"].ToString())),
                                                             InviteDesc = dr["invite_desc"].ToString(),
                                                             RequiredFlag = dr["required_flag"].ToString(),
                                                             SelfRegInvDtlID = dr["self_reg_inv_dtl_id"] == DBNull.Value ? null : Uri.EscapeDataString(objAESEncrypt.ToEnc(dr["self_reg_inv_dtl_id"].ToString())),
                                                             SelfRegImgID = dr["self_reg_img_id"] == DBNull.Value ? null : Uri.EscapeDataString(objAESEncrypt.ToEnc(dr["self_reg_img_id"].ToString())),
                                                             ImageDesc = dr["image_description"].ToString(),
                                                             StepperNumber = dr["stepper_number"] == DBNull.Value ? null : Convert.ToInt64(dr["stepper_number"]),
                                                         }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoSelfRegStepperOutModel>>(message, dtoSelfRegStepper);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoEmpSubmitOutModel>> SelfRegEmpSubmit(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";

                ICollection<DtoEmpSubmitOutModel> DtoEmpSubmit = new Collection<DtoEmpSubmitOutModel>();

                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.GET_SR_EMP_VALIDATION, oracle.oraCon);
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
                            DtoEmpSubmit = (from DataRow dr in oracle.dt.Rows
                                            select new DtoEmpSubmitOutModel()
                                            {
                                                StepperNumber = dr["stepper_number"] == DBNull.Value ? null : Convert.ToInt64(dr["stepper_number"]),
                                                StepperDesc = dr["stepper_desc"] == DBNull.Value ? null : dr["stepper_desc"].ToString(),
                                                ActionDetails = dr["action_details"] == DBNull.Value ? null : dr["action_details"].ToString(),
                                            }).ToList();
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoEmpSubmitOutModel>>(message, DtoEmpSubmit);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public string ManageSelfRegSubmit(DtoManageSelfRegSubmitInModel dtoManageSelfRegSubmitInModel)
        {
            try
            {
                string message = "";

                using (OracleDB oracle = new OracleDB())
                {
                    oracle.oraCmd = new OracleCommand(Procedures.MNG_SR_EMP_SUBMIT, oracle.oraCon);
                    oracle.oraCmd.BindByName = true;
                    oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoManageSelfRegSubmitInModel.Token;
                    oracle.oraCmd.Parameters.Add("P_STATUS", OracleDbType.Varchar2, 40).Value = dtoManageSelfRegSubmitInModel.Status.ToString().ToHTMLEncoded();
                    oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracle.oraCmd.CommandTimeout = 0;
                    oracle.oraCmd.ExecuteNonQuery();
                    message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
                return new string(message);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoManageSelfRegSubmitInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoGetGroupLogoOutModel> GetGroupLogo(DtoBaseInModel dtoGetGroupLogoInModel)
        {
            DtoGetGroupLogoOutModel dtoGetGroupLogoOutModel = new DtoGetGroupLogoOutModel();
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoGetGroupLogoInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoGetGroupLogoInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.SEL_REG_GET_LOGO_BLOB, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoGetGroupLogoInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_OUT_NAME", OracleDbType.Varchar2, 105).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                            if (message == "SUCCESS")
                            {
                                Stream streamFile = (Stream)oracle.oraCmd.Parameters["P_FILE_BYTE"].Value;
                                AttachmentByte attachmentByte = new AttachmentByte();
                                byte[] bytes = attachmentByte.BufferedStream(streamFile);
                                dtoGetGroupLogoOutModel.EmpName = oracle.oraCmd.Parameters["P_OUT_NAME"].Value.ToString();
                                dtoGetGroupLogoOutModel.LogoFile = bytes;
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetGroupLogoOutModel>(message, dtoGetGroupLogoOutModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetGroupLogoInModel.Token);
                return null;
            }
        }

    }
}
