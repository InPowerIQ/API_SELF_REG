/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                            What
----------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                        24-MAR-2023                     Initial.
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DAL_SELF_REG.PII_Services
{
    public class PIIDecryption : IDisposable
    {
        RSA rsa;       
        string token;
        string base64String;
        int paddingLength = 0;
        private bool disposedValue;

        public PIIDecryption(string private_key, string Token)
        {
            if (!string.IsNullOrEmpty(private_key) && (!string.IsNullOrEmpty(Token)))
            {
                token = Token;
                rsa = RSA.Create();
                rsa.FromXmlString(private_key);
            }
            else
                throw new ArgumentException("API Private key Or Token cannot be empty or null.");
        }
        public string ToPIIDec(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    base64String = inputString.Replace('-', '+').Replace('_', '/');
                    paddingLength = base64String.Length % 4;
                    if (paddingLength > 0)
                    {
                        base64String += new string('=', 4 - paddingLength);
                    }
                    return System.Text.Encoding.ASCII.GetString(rsa.Decrypt(Convert.FromBase64String(base64String), RSAEncryptionPadding.Pkcs1));
                }
                else
                    return inputString;
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, token);
                throw new Exception("UNAUTHORIZED", ex);
            }
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (rsa != null)
                    {
                        rsa.Dispose();
                    }
                }
                disposedValue = true;
            }
        }        
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
