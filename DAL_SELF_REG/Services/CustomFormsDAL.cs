/*                          
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Theo T, Santhosh S, MuthuPandi K            10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.AES_Services;
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;

namespace DAL_SELF_REG.Services
{
    public class CustomFormsDAL
    {
        #region For Design binding
        public Tuple<string, GetCustomFormsOutModel> GetCustomForms(GetCustomFormInModel getCustomFormInModel)
        {
            string encKey = "";
            string? pmsg = "";
            try
            {
                GetCustomFormsOutModel getCustomFormsOutModel = new GetCustomFormsOutModel();
                ICollection<SectionOutModel> sectionOutModel = new Collection<SectionOutModel>();
                ICollection<DtoGetPotentialAnswersOutModel> dtogetPotentialAnswersOutModel = new Collection<DtoGetPotentialAnswersOutModel>();
                GetInviteDetailModel getInviteDetailOutModel = new GetInviteDetailModel();
                encKey = AESEncrypt.getEncryptKey(getCustomFormInModel.Token);
                using (OracleDB oracle = new OracleDB())
                {
                    if (encKey != "")
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encKey, getCustomFormInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_CUST_FORM, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = getCustomFormInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_INV_DTL_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(getCustomFormInModel.detail_ID_CustForm);
                            oracle.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_OUT_POT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_OUT_INV_DTL_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraAdp = new OracleDataAdapter(oracle.oraCmd);
                            oracle.oraAdp.Fill(oracle.ds);
                            pmsg = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (pmsg == "SUCCESS")
                            {
                                if (oracle.ds.Tables.Count > 0)
                                {
                                    if (oracle.ds.Tables[0].Rows.Count > 0)
                                    {
                                        sectionOutModel = (from DataRow dr in oracle.ds.Tables[0].Rows
                                                           select new SectionOutModel()
                                                           {
                                                               MainControlID = dr["main_control_id"] == DBNull.Value ? null : dr["main_control_id"].ToString(),
                                                               DetailAnsControlID = dr["det_ans_control_id"] == DBNull.Value ? null : dr["det_ans_control_id"].ToString(),
                                                               QuesSequenceNumber = dr["que_seq_number"] == DBNull.Value ? null : Convert.ToInt64(dr["que_seq_number"]),
                                                               CustFormPanelID = dr["cust_form_panel_id"] == DBNull.Value ? null : Convert.ToInt64(dr["cust_form_panel_id"]),
                                                               PanelDesc = dr["panel_desc"] == DBNull.Value ? null : dr["panel_desc"].ToString(),
                                                               SectionCount = dr["section_count"] == DBNull.Value ? null : Convert.ToDecimal(dr["section_count"]),
                                                               SectionText = dr["section_desc"] == DBNull.Value ? null : dr["section_desc"].ToString(),
                                                               CustFormQuesID = dr["cust_form_ques_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["cust_form_ques_id"].ToString()),
                                                               QuestionNumber = dr["question_number"] == DBNull.Value ? null : dr["question_number"].ToString(),
                                                               QuestionText = dr["question_text"] == DBNull.Value ? null : dr["question_text"].ToString(),
                                                               CusAnsID = dr["cust_form_ans_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["cust_form_ans_id"].ToString()),
                                                               CusAnsText = dr["answer_text"] == DBNull.Value ? null : dr["answer_text"].ToString(),
                                                               CusDetailAnsText = dr["detailed_answer_text"] == DBNull.Value ? null : dr["detailed_answer_text"].ToString(),
                                                               AnsSelections = dr["answer_selections"] == DBNull.Value ? null : dr["answer_selections"].ToString(),
                                                               AnswerType = dr["answer_type"] == DBNull.Value ? null : dr["answer_type"].ToString(),
                                                               Decimals = dr["decimals"] == DBNull.Value ? null : Convert.ToInt64(dr["decimals"]),
                                                               GatherDetailAnsFlag = dr["gather_detail_ans_flag"] == DBNull.Value ? null : dr["gather_detail_ans_flag"].ToString(),
                                                               RequiredFlag = dr["required_flag"] == DBNull.Value ? null : dr["required_flag"].ToString(),
                                                               GatherDetailAnsReqFlag = dr["gather_detail_ans_req_flag"] == DBNull.Value ? null : dr["gather_detail_ans_req_flag"].ToString(),
                                                               CustFormSecID = dr["cust_form_sec_id"] == DBNull.Value ? null : Convert.ToInt64(dr["cust_form_sec_id"]),
                                                               SectionHintText = dr["section_hint_text"] == DBNull.Value ? null : dr["section_hint_text"].ToString(),
                                                               HintText = dr["question_hint_text"] == DBNull.Value ? null : dr["question_hint_text"].ToString(),
                                                               HelpText = dr["question_help_text"] == DBNull.Value ? null : dr["question_help_text"].ToString(),
                                                               QuesLength = dr["ques_length"] == DBNull.Value ? null : Convert.ToDecimal(dr["ques_length"])
                                                           }).ToList();
                                    }
                                    if (oracle.ds.Tables[1].Rows.Count > 0)
                                    {
                                        dtogetPotentialAnswersOutModel = (from DataRow dr in oracle.ds.Tables[1].Rows
                                                                          select new DtoGetPotentialAnswersOutModel()
                                                                          {
                                                                              cust_pot_ans_id = Convert.ToInt64(dr["cust_pot_ans_id"]),
                                                                              PotAnsDesc = dr["description"].ToString(),
                                                                              cust_form_ques_id = objAESEncrypt.ToEnc(dr["cust_form_ques_id"].ToString()),
                                                                              gather_detail_ans_req_flag = dr["gather_detail_ans_req_flag"].ToString(),
                                                                              display_seq = Convert.ToInt64(dr["display_seq"]),
                                                                              Maxlength = Convert.ToDecimal(dr["max_length"])
                                                                          }).ToList();
                                    }
                                    if (oracle.ds.Tables[2].Rows.Count > 0)
                                    {
                                        getInviteDetailOutModel = new GetInviteDetailModel()
                                        {
                                            CustomFormID = oracle.ds.Tables[2].Rows[0]["cust_form_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(oracle.ds.Tables[2].Rows[0]["cust_form_id"].ToString()),
                                            InviteDesc = oracle.ds.Tables[2].Rows[0]["description"] == DBNull.Value ? null : oracle.ds.Tables[2].Rows[0]["description"].ToString(),
                                            StepperNumber = Convert.ToInt64(oracle.ds.Tables[2].Rows[0]["display_order"].ToString()),
                                            FormType = oracle.ds.Tables[2].Rows[0]["custom_form_report_type"] == DBNull.Value ? null : oracle.ds.Tables[2].Rows[0]["custom_form_report_type"].ToString()
                                        };
                                    }
                                }
                                GetCustomFormsOutModel getFinalCustomFormsOutModel = new GetCustomFormsOutModel()
                                {
                                    dtoSectionOutModel = sectionOutModel.ToList(),
                                    dtoGetPotentialAnswersOutModel = dtogetPotentialAnswersOutModel.ToList(),
                                    getInviteDetailModel = getInviteDetailOutModel
                                };
                                return new Tuple<string, GetCustomFormsOutModel>(pmsg, getFinalCustomFormsOutModel);
                            }
                        }
                    }
                    return new Tuple<string, GetCustomFormsOutModel>(pmsg, getCustomFormsOutModel);
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, getCustomFormInModel.Token);
                return null;
            }
        }

        #endregion

        #region  For Saving Custom Forms
        public string GetSaveUpdateAnswer(SaveCustomFormsInModel saveCustomFormsInModel)
        {
            string pmsg = string.Empty;
            string encKey = "";
            try
            {
                using (OracleDB oracle = new OracleDB())
                {
                    encKey = AESEncrypt.getEncryptKey(saveCustomFormsInModel.Token);
                    if (encKey != "")
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encKey, saveCustomFormsInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.MNG_SEL_REG_CUS_FORM, oracle.oraCon);
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = saveCustomFormsInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_INV_DTL_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(saveCustomFormsInModel.P_SELF_REG_INV_DTL_ID);
                            ICollection<DtoSaveCustomForms> dtoSaveCustomFormsModel = new Collection<DtoSaveCustomForms>();
                            saveCustomFormsInModel.P_CUST_FORM_DATA_XML.ForEach(x =>
                            {
                                dtoSaveCustomFormsModel.Add(new DtoSaveCustomForms
                                {
                                    AnswerText = x.AnswerText,
                                    DetailAnswerText = x.DetailAnswerText,
                                    AnswerID = x.AnswerID == null ? null : Convert.ToInt32(objAESEncrypt.ToDec(x.AnswerID)),
                                    PotentialAnswerID = x.PotentialAnswerID,
                                    QuestionID = Convert.ToInt32(objAESEncrypt.ToDec(x.QuestionID))
                                });
                            });
                            OracleParameter addArray = new OracleParameter
                            {
                                ParameterName = "P_CUST_FORM_SAVE_LIST",
                                OracleDbType = OracleDbType.Object,
                                UdtTypeName = "selfregowner.SELF_REG_CUST_FORM_TAB_TYPE",
                                Value = dtoSaveCustomFormsModel.ToArray()
                            };
                            oracle.oraCmd.Parameters.Add(addArray);
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            pmsg = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (pmsg == "SUCCESS")
                            {
                                return new string(pmsg);
                            }
                        }
                    }
                    return new string(pmsg);
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, saveCustomFormsInModel.Token);
                return null;
            }
        }
        #endregion

        #region Autosave Save procedure

        public Tuple<string, string>  GetAutoSaveUpdateAnswer(SaveAutoCFInModel saveCustomFormsInModel)
        {
            string pmsg = string.Empty; 
            string encKey = "";string? pAnsID = String.Empty ;
            try
            {
                using (OracleDB oracle = new OracleDB())
                {
                    encKey = AESEncrypt.getEncryptKey(saveCustomFormsInModel.Token);
                    if (encKey != "")
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encKey, saveCustomFormsInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.MNG_AUTO_SR_CF_FORM, oracle.oraCon);
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = saveCustomFormsInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_INV_DTL_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(saveCustomFormsInModel.DetailID);
                            oracle.oraCmd.Parameters.Add("P_ANSWER_TEXT", OracleDbType.Clob).Value = saveCustomFormsInModel.AnswerText;
                            oracle.oraCmd.Parameters.Add("P_DETAIL_ANSWER_TEXT", OracleDbType.Varchar2).Value = saveCustomFormsInModel.DetailAnswerText;
                            oracle.oraCmd.Parameters.Add("P_ANSWER_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(saveCustomFormsInModel.AnsID);
                            oracle.oraCmd.Parameters.Add("P_POT_ANS", OracleDbType.Varchar2).Value = saveCustomFormsInModel.PotAns;
                            oracle.oraCmd.Parameters.Add("P_QUES_ID", OracleDbType.Int64).Value = objAESEncrypt.ToDec(saveCustomFormsInModel.QuesID);
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_OUT_ANS_ID", OracleDbType.Int64, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            pmsg = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            pAnsID = oracle.oraCmd.Parameters["P_OUT_ANS_ID"].Value.ToString() == "null" ? null : objAESEncrypt.ToEnc(oracle.oraCmd.Parameters["P_OUT_ANS_ID"].Value.ToString());
                            if (pmsg == "SUCCESS")
                            {
                                return new Tuple<string, string>(pmsg, pAnsID);
                            }
                        }
                    }
                    return new Tuple<string, string>(pmsg, pAnsID);
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, saveCustomFormsInModel.Token);
                return null;
            }
        }


        #endregion
    }
}
