/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                            What
----------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                        24-MAR-2023                     Initial.
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_SELF_REG.Extension;
using System.Security.Cryptography;

namespace DAL_SELF_REG.PII_Services
{
    public class PIIEncryption : IDisposable
    {
        RSA rsa = null;
        string token = null;
        private bool disposedValue;

        public PIIEncryption(string public_key, string Token)
        {
            if (!string.IsNullOrEmpty(public_key) && (!string.IsNullOrEmpty(Token)))
            {
                token = Token;
                rsa = RSA.Create(512);
                rsa.FromXmlString(public_key);
            }
            else
                throw new ArgumentException("Browser public key Or Token cannot be empty or null.");
        }
        public string ToPIIEnc(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    return Convert.ToBase64String(rsa.Encrypt(System.Text.Encoding.ASCII.GetBytes(inputString), RSAEncryptionPadding.Pkcs1));
                }
                else
                {
                    return inputString;
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, token);
                throw new Exception("UNAUTHORIZED",ex);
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
