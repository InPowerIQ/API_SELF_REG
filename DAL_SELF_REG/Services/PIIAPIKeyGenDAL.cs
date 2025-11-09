/*--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                                10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.Models;
using DAL_SELF_REG.OracleConnectionServices;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DAL_SELF_REG.Services
{
    public class PIIAPIKeyGenDAL
    {
        #region PII Key Generation
        public Tuple<string, PIIAPIKeyOutModel> PiiApiKeyGen(PIIBrowKeyInModel pIIBrowKeyInModel)
        {
            string pmsg = string.Empty;
            try
            {
                string piiApiKey = PIIAPIKeyGeneration();
                string apiPubKey = string.Empty;
                string apiPvtKey = string.Empty;
                PIIAPIKeyOutModel pIIAPIKeyOutModel = new();

                if (!string.IsNullOrEmpty(piiApiKey))
                {
                    apiPubKey = piiApiKey.Split("|")[0].ToString();
                    apiPvtKey = piiApiKey.Split("|")[1].ToString();                
               
                    
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        oracleDB.oraCmd = new OracleCommand(Procedures.SET_PII_KEY_VALS, oracleDB.oraCon);
                        oracleDB.oraCmd.BindByName = true;
                        oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = pIIBrowKeyInModel.Token;
                        oracleDB.oraCmd.Parameters.Add("P_PII_BROW_PUB_KEY", OracleDbType.Varchar2, 500).Value = pIIBrowKeyInModel.BrowPubKey;
                        oracleDB.oraCmd.Parameters.Add("P_PII_API_PVT_KEY", OracleDbType.Varchar2, 2000).Value = apiPvtKey;
                        oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracleDB.oraCmd.CommandTimeout = 0;
                        oracleDB.oraCmd.ExecuteNonQuery();
                        pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        if (pmsg == "SUCCESS")
                        {
                            pIIAPIKeyOutModel.ApiPubKey = apiPubKey;
                            StaticValues.browPubKey.Add(pIIBrowKeyInModel.Token, pIIBrowKeyInModel.BrowPubKey);
                            StaticValues.apiPvtKey.Add(pIIBrowKeyInModel.Token, apiPvtKey);
                        }
                    }
                }
                return new Tuple<string, PIIAPIKeyOutModel>("SUCCESS", pIIAPIKeyOutModel);
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, pIIBrowKeyInModel.Token);
                return null;
            }
        }
        private string PIIAPIKeyGeneration()
        {
            try
            {
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(512))
                {
                    string privateKey = rsa.ToXmlString(true);
                    string pubKey = RSAKeysToPEM.GetPublicPEM(rsa);
                    string key = pubKey + '|' + privateKey;
                    return key;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("PIIAPIKeyGeneration", ex);
            }
        }
        // To convert the RSA keys from XML to PEM format
        private static class RSAKeysToPEM
        {
            public static String GetPrivatePEM(RSACryptoServiceProvider csp)
            {
                TextWriter outputStream = new StringWriter();

                if (csp.PublicOnly) throw new ArgumentException("CSP does not contain a private key", "csp");
                var parameters = csp.ExportParameters(true);
                using (var stream = new MemoryStream())
                {
                    var writer = new BinaryWriter(stream);
                    writer.Write((byte)0x30); // SEQUENCE
                    using (var innerStream = new MemoryStream())
                    {
                        var innerWriter = new BinaryWriter(innerStream);
                        EncodeIntegerBigEndian(innerWriter, new byte[] { 0x00 }); // Version
                        EncodeIntegerBigEndian(innerWriter, parameters.Modulus);
                        EncodeIntegerBigEndian(innerWriter, parameters.Exponent);
                        EncodeIntegerBigEndian(innerWriter, parameters.D);
                        EncodeIntegerBigEndian(innerWriter, parameters.P);
                        EncodeIntegerBigEndian(innerWriter, parameters.Q);
                        EncodeIntegerBigEndian(innerWriter, parameters.DP);
                        EncodeIntegerBigEndian(innerWriter, parameters.DQ);
                        EncodeIntegerBigEndian(innerWriter, parameters.InverseQ);
                        var length = (int)innerStream.Length;
                        EncodeLength(writer, length);
                        writer.Write(innerStream.GetBuffer(), 0, length);
                    }

                    var base64 = Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length).ToCharArray();
                    outputStream.WriteLine("-----BEGIN RSA PRIVATE KEY-----");
                    // Output as Base64 with lines chopped at 64 characters
                    for (var i = 0; i < base64.Length; i += 64)
                    {
                        outputStream.WriteLine(base64, i, Math.Min(64, base64.Length - i));
                    }
                    outputStream.WriteLine("-----END RSA PRIVATE KEY-----");
                }

                return outputStream.ToString();
            }

            public static String GetPublicPEM(RSACryptoServiceProvider csp)
            {
                TextWriter outputStream = new StringWriter();

                var parameters = csp.ExportParameters(false);
                using (var stream = new MemoryStream())
                {
                    var writer = new BinaryWriter(stream);
                    writer.Write((byte)0x30); // SEQUENCE
                    using (var innerStream = new MemoryStream())
                    {
                        var innerWriter = new BinaryWriter(innerStream);
                        EncodeIntegerBigEndian(innerWriter, new byte[] { 0x00 }); // Version
                        EncodeIntegerBigEndian(innerWriter, parameters.Modulus);
                        EncodeIntegerBigEndian(innerWriter, parameters.Exponent);

                        //All Parameter Must Have Value so Set Other Parameter Value Whit Invalid Data  (for keeping Key Structure  use "parameters.Exponent" value for invalid data)
                        EncodeIntegerBigEndian(innerWriter, parameters.Exponent); // instead of parameters.D
                        EncodeIntegerBigEndian(innerWriter, parameters.Exponent); // instead of parameters.P
                        EncodeIntegerBigEndian(innerWriter, parameters.Exponent); // instead of parameters.Q
                        EncodeIntegerBigEndian(innerWriter, parameters.Exponent); // instead of parameters.DP
                        EncodeIntegerBigEndian(innerWriter, parameters.Exponent); // instead of parameters.DQ
                        EncodeIntegerBigEndian(innerWriter, parameters.Exponent); // instead of parameters.InverseQ

                        var length = (int)innerStream.Length;
                        EncodeLength(writer, length);
                        writer.Write(innerStream.GetBuffer(), 0, length);
                    }

                    var base64 = Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length).ToCharArray();
                    outputStream.WriteLine("-----BEGIN PUBLIC KEY-----");
                    // Output as Base64 with lines chopped at 64 characters
                    for (var i = 0; i < base64.Length; i += 64)
                    {
                        outputStream.WriteLine(base64, i, Math.Min(64, base64.Length - i));
                    }
                    outputStream.WriteLine("-----END PUBLIC KEY-----");

                    return outputStream.ToString();
                }
            }

            private static void EncodeLength(BinaryWriter stream, int length)
            {
                if (length < 0) throw new ArgumentOutOfRangeException("length", "Length must be non-negative");
                if (length < 0x80)
                {
                    // Short form
                    stream.Write((byte)length);
                }
                else
                {
                    // Long form
                    var temp = length;
                    var bytesRequired = 0;
                    while (temp > 0)
                    {
                        temp >>= 8;
                        bytesRequired++;
                    }
                    stream.Write((byte)(bytesRequired | 0x80));
                    for (var i = bytesRequired - 1; i >= 0; i--)
                    {
                        stream.Write((byte)(length >> (8 * i) & 0xff));
                    }
                }
            }

            private static void EncodeIntegerBigEndian(BinaryWriter stream, byte[] value, bool forceUnsigned = true)
            {
                stream.Write((byte)0x02); // INTEGER
                var prefixZeros = 0;
                for (var i = 0; i < value.Length; i++)
                {
                    if (value[i] != 0) break;
                    prefixZeros++;
                }
                if (value.Length - prefixZeros == 0)
                {
                    EncodeLength(stream, 1);
                    stream.Write((byte)0);
                }
                else
                {
                    if (forceUnsigned && value[prefixZeros] > 0x7f)
                    {
                        // Add a prefix zero to force unsigned if the MSB is 1
                        EncodeLength(stream, value.Length - prefixZeros + 1);
                        stream.Write((byte)0);
                    }
                    else
                    {
                        EncodeLength(stream, value.Length - prefixZeros);
                    }
                    for (var i = prefixZeros; i < value.Length; i++)
                    {
                        stream.Write(value[i]);
                    }
                }
            }
        }
        #endregion
    }
}
