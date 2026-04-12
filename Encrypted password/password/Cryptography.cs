using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace password
{
    public static class Cryptography
    {
        private const string DEFAULT_KEY_CONTAINER = "__S121_";
        private static string KeyVersion = ConfigurationManager.AppSettings["KeyVersion"] ?? System.DateTime.Now.Year.ToString();
        private const int MAX_DATA_LENGTH_SUPPORTED = 85;

        private static string KeyContainerName { get { return DEFAULT_KEY_CONTAINER + KeyVersion; } }

        private static RSACryptoServiceProvider GetCryptoService(string containerName = null)
        {
            CspParameters cspParams = new CspParameters();
            cspParams.KeyContainerName = containerName ?? KeyContainerName;
            cspParams.Flags = CspProviderFlags.UseMachineKeyStore | CspProviderFlags.UseNonExportableKey;

            RSACryptoServiceProvider cryptoService = new RSACryptoServiceProvider(cspParams);
            return cryptoService;
        }

        public static string Encrypt(string plainText)
        {
            //Check the max supported length
            if (plainText.Length > MAX_DATA_LENGTH_SUPPORTED)
            {
                throw new System.Exception("The encryption attempt failed. Large strings ");
            }

            byte[] encryptedData;

            using (RSACryptoServiceProvider cryptoService = GetCryptoService())
            {
                byte[] cipherText = Encoding.UTF8.GetBytes(plainText);
                encryptedData = cryptoService.Encrypt(cipherText, true);
            }

            return string.Format("{0}_{1}", KeyVersion, System.Convert.ToBase64String(encryptedData));
        }

        public static string Decrypt(string encryptedData)
        {
            byte[] decryptedData;
            string containerName = null;
            string encryptedText = encryptedData;

            if (encryptedData.Contains("_"))
            {
                string encryptedDataKeyVersion = encryptedData.Split('_')[0];
                containerName = DEFAULT_KEY_CONTAINER + encryptedDataKeyVersion;
                encryptedData = encryptedData.Split('_')[1];
            }

            using (RSACryptoServiceProvider cryptoService = GetCryptoService(containerName))
            {
                byte[] decodedData = System.Convert.FromBase64String(encryptedData);
                decryptedData = cryptoService.Decrypt(decodedData, true);
            }

            return Encoding.UTF8.GetString(decryptedData);
        }

        public static string ComputeHash(string plainText)
        {
            string hashedData = string.Empty;
            using (SHA512 sha = new SHA512Managed())
            {
                byte[] data = Encoding.UTF8.GetBytes(plainText);
                byte[] hashedBytes = sha.ComputeHash(data);
                hashedData = System.Convert.ToBase64String(hashedBytes);
            }
            return hashedData;
        }
    }
}
