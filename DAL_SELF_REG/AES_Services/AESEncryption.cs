/* --------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------------------------------------
    Padmanaban R                        28-APR-2023         Initial.

     BharatiSenthil Kumar C             06-Dec-2024         Added Code for Enc and Dec appsettings.json and Comments
--------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_SELF_REG.Extension;
using DAL_SELF_REG.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DAL_SELF_REG.AES_Services

/// <summary>
/// Class <c>AESEncrypt</c> Encypt / Decrypt the given string.
/// </summary>
{
    public class AESEncrypt : IDisposable
    {
        Aes aes;
        ICryptoTransform encryptor;
        ICryptoTransform decryptor;
        string? decryptedData;
        string token;
        private bool disposedValue;
        public static string? ConnectionString { get; set; }


        /// <summary>
        /// Method <c>GenerateRandomKey</c> Generates 32 Byte AES Random Key and returns as Base64EncodedString.
        /// </summary>
        /// <returns>
        /// 32 Byte AES Random Key as Base64EncodedString
        /// </returns>
        public static string GenerateRandomKey()
        {
            using (Aes aesAlgorithm = Aes.Create())
            {
                aesAlgorithm.KeySize = 256;
                aesAlgorithm.GenerateKey();

                string keyBase64 = Convert.ToBase64String(aesAlgorithm.Key);
                return keyBase64;
            }
        }
        public AESEncrypt(string ENCRYPTION_KEY, string Token)
        {
            if (!string.IsNullOrEmpty(ENCRYPTION_KEY) && (!string.IsNullOrEmpty(Token)))
            {
                token = Token;
                aes = Aes.Create();
                aes.Key = Convert.FromBase64String(ENCRYPTION_KEY.Split('|')[0]);
                aes.IV = Convert.FromBase64String(ENCRYPTION_KEY.Split('|')[1]);
                encryptor = aes.CreateEncryptor();
                decryptor = aes.CreateDecryptor();
            }
            else
                throw new ArgumentException("Encryption key Or Token cannot be empty or null.");
        }


        /// <summary>
        /// Contructor <c>AESEncrypt</c> Inits the AES KEY as well as the Encryptor and Decryptor. The Key should be in Base64EncodedString Format
        /// </summary>
        public AESEncrypt(string ENCRYPTION_KEY)
        {
            token = "Program.cs";
            if (!string.IsNullOrEmpty(ENCRYPTION_KEY))
            {
                byte[] iv = new byte[16];
                aes = Aes.Create();
                aes.Key = Convert.FromBase64String(ENCRYPTION_KEY);
                aes.IV = iv;
                encryptor = aes.CreateEncryptor();
                decryptor = aes.CreateDecryptor();
            }
            else
                throw new ArgumentException("Encryption key Or Token cannot be empty or null.");
        }
        public string ToEnc(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    MemoryStream ms = new MemoryStream();
                    CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(inputString);
                    }
                    return Convert.ToHexString(ms.ToArray());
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


        /// <summary>
        /// Method <c>EncToBase64</c> Encrypts the given string and returns as Base64EncodedString.
        /// </summary>
        /// <returns>
        /// Base64EncodedString
        /// </returns>
        public string EncToBase64(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    MemoryStream ms = new MemoryStream();
                    CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(inputString);
                    }
                    return Convert.ToBase64String(ms.ToArray());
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
        public string ToDec(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    byte[] cipher = Convert.FromHexString(inputString);
                    MemoryStream ms = new MemoryStream(cipher);
                    CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        decryptedData = sr.ReadToEnd();
                    }
                    return decryptedData;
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


        /// <summary>
        /// Method <c>DecFromBase64</c> Decrypts the given Base64EncodedString string and retuns as string.
        /// (<paramref name="inputString"/>).
        /// </summary>
        /// <param name="inputString">
        /// Encrypted Text as Base64EncodedString
        /// </param>
        public string DecFromBase64(string inputString)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputString))
                {
                    byte[] cipher = Convert.FromBase64String(inputString);
                    MemoryStream ms = new MemoryStream(cipher);
                    CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        decryptedData = sr.ReadToEnd();
                    }
                    return decryptedData;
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
                    aes.Dispose();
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
        public static string getEncryptKey(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                return StaticValues.TokenList.FirstOrDefault(x => x.Key == token).Value;
            }
            else
                throw new ArgumentException("Token cannot be empty or null.");
        }
        public static (string browPubKey, string apiPvtKey) getPIIKeys(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                return (StaticValues.browPubKey.FirstOrDefault(x => x.Key == token).Value, StaticValues.apiPvtKey.FirstOrDefault(x => x.Key == token).Value);
            }
            else
                throw new ArgumentException("Token cannot be empty or null.");
        }
    }
    public class URLDec : IDisposable
    {
        Aes aes;
        ICryptoTransform decryptor;
        string? encryptedSelRegID;
        string? keyBase;
        string? decryptedID;
        private bool disposedValue;
        public string ToDec(string SelRegURLVal)
        {
            try
            {
                if (!string.IsNullOrEmpty(SelRegURLVal))
                {
                    encryptedSelRegID = SelRegURLVal.Split('_')[0];
                    keyBase = SelRegURLVal.Split('_')[1];
                    GenEncKeyFromBase(keyBase);
                    decryptor = aes.CreateDecryptor();

                    if (!string.IsNullOrEmpty(encryptedSelRegID))
                    {
                        byte[] cipher = Convert.FromBase64String(encryptedSelRegID);
                        MemoryStream ms = new MemoryStream(cipher);
                        CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            decryptedID = sr.ReadToEnd();
                        }
                        return decryptedID;
                    }
                    else
                    {
                        throw new ArgumentException("Self Reg encrypted URL cannot be empty or null.");
                    }
                }
                else
                {
                    throw new ArgumentException("Self Reg encrypted URL cannot be empty or null.");
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, "URL Decryption");
                throw new Exception("UNAUTHORIZED", ex);
            }
        }
        private void GenEncKeyFromBase(string keyBase)
        {
            try
            {
                if (!string.IsNullOrEmpty(keyBase))
                {
                    string keyBaseSubStr = keyBase.Substring(11, 2) + keyBase.Substring(3, 8) + keyBase.Substring(1, 3) +
                        keyBase.Substring(6, 7) + keyBase.Substring(10, 4) + keyBase.Substring(15, 8);
                    string outkeyBaseSubStr = keyBaseSubStr.Substring(0, 6) + Convert.ToBase64String(Encoding.ASCII.GetBytes(keyBaseSubStr)).Substring(6);
                    byte[] hashBytes;
                    using (SHA256 sha256 = SHA256.Create())
                    {
                        hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(outkeyBaseSubStr));
                    }
                    aes = Aes.Create();
                    aes.Key = hashBytes;
                    aes.IV = Convert.FromBase64String(outkeyBaseSubStr.Substring(0, 22) + "==");
                }
            }
            catch (Exception ex)
            {
                SelfRegLogs.AddLogForToken(ex, "URL Decryption");
                throw new Exception("Method - GenEncKeyFromBase", ex);
            }
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (aes != null)
                    {
                        aes.Dispose();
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
