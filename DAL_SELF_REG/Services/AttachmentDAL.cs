/*------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K, Vignesh AB                10-APR-2023              		    Initial
Vignesh AB                              05-SEP-2024                         Added new methods for I9 document changes objects                       
----------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;

namespace DAL_SELF_REG.Services
{
    public class AttachmentDAL
    {
        #region Self Registration Attachment
        public Tuple<string, IEnumerable<DtoGetSelfRegAttachmentInfoOutModel>> GetSelfRegAttachmentInfo(DtoGetSelfRegAttachmentInfoInModel dtoGetSelfRegAttachmentInfoInModel)
        {
            try
            {
                string encryptKey = "", message = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoGetSelfRegAttachmentInfoInModel.Token);

                ICollection<DtoGetSelfRegAttachmentInfoOutModel> dtoGetSelfRegAttachmentInfoOutModel = new Collection<DtoGetSelfRegAttachmentInfoOutModel>();

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoGetSelfRegAttachmentInfoInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_INV_DTL_ATTACHMENTS, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoGetSelfRegAttachmentInfoInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_INV_DTL_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoGetSelfRegAttachmentInfoInModel.SelfRegInvDtlID);
                            oracle.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraAdp = new OracleDataAdapter(oracle.oraCmd);
                            oracle.oraAdp.Fill(oracle.dt);
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracle.dt.Rows.Count > 0)
                                {
                                    dtoGetSelfRegAttachmentInfoOutModel = (from DataRow dr in oracle.dt.Rows
                                                                           select new DtoGetSelfRegAttachmentInfoOutModel()
                                                                           {
                                                                               AttID = dr["self_reg_att_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["self_reg_att_id"].ToString()),
                                                                               FileDesc = dr["file_description"] == DBNull.Value ? null : dr["file_description"].ToString(),
                                                                               FileName = dr["file_name"] == DBNull.Value ? null : dr["file_name"].ToString(),
                                                                               AttTypeID = dr["att_typ_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["att_typ_id"].ToString()),
                                                                               InviteDesc = dr["invite_description"] == DBNull.Value ? null : dr["invite_description"].ToString(),
                                                                               AllowMultipleFlag = dr["allow_multiple_flag"] == DBNull.Value ? null : dr["allow_multiple_flag"].ToString(),
                                                                               RequiredFlag = dr["required_flag"] == DBNull.Value ? null : dr["required_flag"].ToString(),
                                                                               FileType = dr["file_type"] == DBNull.Value ? null : dr["file_type"].ToString()
                                                                           }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSelfRegAttachmentInfoOutModel>>(message, dtoGetSelfRegAttachmentInfoOutModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetSelfRegAttachmentInfoInModel.Token);
                return null;

            }
        }

        public string ImportFileSelfRegAttachment(DtoImportFileSelfRegAttachmentInModel dtoImportFileSelfRegAttachmentInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoImportFileSelfRegAttachmentInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoImportFileSelfRegAttachmentInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_UPLOAD_ATTACHMENT, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoImportFileSelfRegAttachmentInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_INV_DTL_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoImportFileSelfRegAttachmentInModel.SelfRegInvDtlID);
                            oracle.oraCmd.Parameters.Add("P_DESCRIPTION", OracleDbType.Varchar2, 200).Value = dtoImportFileSelfRegAttachmentInModel.FileDesc.ToString();
                            oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 60).Value = dtoImportFileSelfRegAttachmentInModel.FileName.ToString();
                            oracle.oraCmd.Parameters.Add("P_FILE_TYPE", OracleDbType.Varchar2, 20).Value = dtoImportFileSelfRegAttachmentInModel.FileType;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Value = dtoImportFileSelfRegAttachmentInModel.filebyte;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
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
                SelfRegLogs.AddLogForToken(ex, dtoImportFileSelfRegAttachmentInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoSelfRegExportFileOutModel> ExportFileSelfRegAttachment(DtoExportFileSelfRegAttachmentInModel dtoExportFileSelfRegAttachmentInModel)
        {
            DtoSelfRegExportFileOutModel dtoSelfRegExportFileOutModel = new DtoSelfRegExportFileOutModel();

            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoExportFileSelfRegAttachmentInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoExportFileSelfRegAttachmentInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_DOWNLOAD_ATTACHMENT, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoExportFileSelfRegAttachmentInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_ATT_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoExportFileSelfRegAttachmentInModel.SelfRegAttID);
                            oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                            if (message == "SUCCESS")
                            {
                                Stream streamFile = (Stream)oracle.oraCmd.Parameters["P_FILE_BYTE"].Value;
                                AttachmentByte attachmentByte = new AttachmentByte();
                                byte[] bytes = attachmentByte.BufferedStream(streamFile);
                                dtoSelfRegExportFileOutModel.ExportFile = bytes;
                                dtoSelfRegExportFileOutModel.ExportFileName = oracle.oraCmd.Parameters["P_FILE_NAME"].Value.ToString();
                            }
                        }
                    }
                }
                return new Tuple<string, DtoSelfRegExportFileOutModel>(message, dtoSelfRegExportFileOutModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoExportFileSelfRegAttachmentInModel.Token);
                return null;

            }
        }
       
        public string UpdateSelfRegAttDesc(DtoUpdateSelfRegAttDescInModel dtoUpdateSelfRegAttDescInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoUpdateSelfRegAttDescInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoUpdateSelfRegAttDescInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_UPD_ATT_DESC, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoUpdateSelfRegAttDescInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_ATT_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoUpdateSelfRegAttDescInModel.SelfRegAttID);
                            oracle.oraCmd.Parameters.Add("P_DESCRIPTION", OracleDbType.Varchar2, 200).Value = dtoUpdateSelfRegAttDescInModel.FileDesc.ToString();
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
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
                SelfRegLogs.AddLogForToken(ex, dtoUpdateSelfRegAttDescInModel.Token);
                return null;
            }
        }

        public string DeleteSelfRegAtt(DtoDeleteSelfRegAttInModel dtoDeleteSelfRegAttInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoDeleteSelfRegAttInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoDeleteSelfRegAttInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.MNG_SEL_REG_DEL_ATT, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoDeleteSelfRegAttInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_ATT_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoDeleteSelfRegAttInModel.SelfRegAttID);
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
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
                SelfRegLogs.AddLogForToken(ex, dtoDeleteSelfRegAttInModel.Token);
                return null;
            }
        }
        #endregion

        #region Self Registration i9-attachment
        public Tuple<string, IEnumerable<DtoGetSelfRegI9AttachmentInfoOutModel>> GetSelfRegI9AttachmentInfo(DtoGetSelfRegI9AttachmentInfoInModel dtoGetSelfRegI9AttachmentInfoInModel)
        {
            try
            {
                string encryptKey = "", message = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoGetSelfRegI9AttachmentInfoInModel.Token);

                ICollection<DtoGetSelfRegI9AttachmentInfoOutModel> dtoGetSelfRegI9AttachmentInfoOutModel = new Collection<DtoGetSelfRegI9AttachmentInfoOutModel>();

                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoGetSelfRegI9AttachmentInfoInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_I9_ATTACHMENTS, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoGetSelfRegI9AttachmentInfoInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_INV_DTL_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoGetSelfRegI9AttachmentInfoInModel.SelfRegInvDtlID);
                            oracle.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraAdp = new OracleDataAdapter(oracle.oraCmd);
                            oracle.oraAdp.Fill(oracle.dt);
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracle.dt.Rows.Count > 0)
                                {
                                    dtoGetSelfRegI9AttachmentInfoOutModel = (from DataRow dr in oracle.dt.Rows
                                                                           select new DtoGetSelfRegI9AttachmentInfoOutModel()
                                                                           {
                                                                               AttID = dr["self_reg_att_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["self_reg_att_id"].ToString()),
                                                                               FileDesc = dr["file_description"] == DBNull.Value ? null : dr["file_description"].ToString(),
                                                                               FileName = dr["file_name"] == DBNull.Value ? null : dr["file_name"].ToString(),
                                                                               AttTypeID = dr["att_typ_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["att_typ_id"].ToString()),
                                                                               InviteDesc = dr["invite_description"] == DBNull.Value ? null : dr["invite_description"].ToString(),
                                                                               AllowMultipleFlag = dr["allow_multiple_flag"] == DBNull.Value ? null : dr["allow_multiple_flag"].ToString(),
                                                                               RequiredFlag = dr["required_flag"] == DBNull.Value ? null : dr["required_flag"].ToString(),
                                                                               FileType = dr["file_type"] == DBNull.Value ? null : dr["file_type"].ToString(),
                                                                               I9AttTypCode = dr["i9_att_typ_code"] == DBNull.Value ? null : dr["i9_att_typ_code"].ToString(),
                                                                               I9AttDesc = dr["i9_att_desc"] == DBNull.Value ? null : dr["i9_att_desc"].ToString(),
                                                                               ListType = dr["list_type"] == DBNull.Value ? null : dr["list_type"].ToString()
                                                                           }).ToList();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSelfRegI9AttachmentInfoOutModel>>(message, dtoGetSelfRegI9AttachmentInfoOutModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, dtoGetSelfRegI9AttachmentInfoInModel.Token);
                return null;

            }
        }
        
        public string ImportSelfRegI9Attachment(DtoImportSelfRegI9AttachmentInModel dtoImportSelfRegI9AttachmentInModel)
        {
            try
            {
                string message = "", encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoImportSelfRegI9AttachmentInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoImportSelfRegI9AttachmentInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.UPLOAD_I9_ATTACHMENT, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoImportSelfRegI9AttachmentInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_INV_DTL_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(dtoImportSelfRegI9AttachmentInModel.SelfRegInvDtlID);
                            oracle.oraCmd.Parameters.Add("P_DESCRIPTION", OracleDbType.Varchar2, 200).Value = dtoImportSelfRegI9AttachmentInModel.FileDesc.ToString();
                            oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 60).Value = dtoImportSelfRegI9AttachmentInModel.FileName.ToString();
                            oracle.oraCmd.Parameters.Add("P_FILE_TYPE", OracleDbType.Varchar2, 20).Value = dtoImportSelfRegI9AttachmentInModel.FileType;
                            oracle.oraCmd.Parameters.Add("P_I9_ATT_TYP_CODE", OracleDbType.Varchar2, 10).Value = dtoImportSelfRegI9AttachmentInModel.I9AttTypCode;
                            oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Value = dtoImportSelfRegI9AttachmentInModel.filebyte;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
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
                SelfRegLogs.AddLogForToken(ex, dtoImportSelfRegI9AttachmentInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
