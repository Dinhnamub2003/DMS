using Project.Data.Entity;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Project.Service.Service.EncryptManager
{
    public class EncryptionService : IEncryptService
    {
        private const int KeySize = 128; // bits

        public byte[] GenerateKey()
        {
            try
            {
                using var aes = Aes.Create();
                aes.KeySize = KeySize;
                aes.GenerateKey();
                return aes.Key;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo key", ex);
            }
        }

        public string EncryptToBase64(byte[] content, byte[] key)
        {
            try
            {
                using var aes = Aes.Create();
                aes.KeySize = KeySize;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.GenerateIV();

                using var encryptor = aes.CreateEncryptor();
                var encryptedBytes = encryptor.TransformFinalBlock(content, 0, content.Length);

                var result = new byte[aes.IV.Length + encryptedBytes.Length];
                Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
                Buffer.BlockCopy(encryptedBytes, 0, result, aes.IV.Length, encryptedBytes.Length);

                return Convert.ToBase64String(result);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi encrypt", ex);
            }
        }

        public byte[] DecryptFromBase64(string encryptedContent, byte[] key)
        {
            try
            {
                byte[] fullCipher = Convert.FromBase64String(encryptedContent);

                using var aes = Aes.Create();
                aes.KeySize = KeySize;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;

                int ivLength = aes.BlockSize / 8;
                byte[] iv = new byte[ivLength];
                byte[] cipherBytes = new byte[fullCipher.Length - ivLength];

                Buffer.BlockCopy(fullCipher, 0, iv, 0, ivLength);
                Buffer.BlockCopy(fullCipher, ivLength, cipherBytes, 0, cipherBytes.Length);

                aes.IV = iv;

                using var decryptor = aes.CreateDecryptor();
                return decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi decryption", ex);
            }
        }

        public string KeyToString(byte[] key)
        {
            try
            {
                return Convert.ToBase64String(key);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi converting key to string", ex);
            }
        }

        public byte[] StringToKey(string keyStr)
        {
            try
            {
                return Convert.FromBase64String(keyStr);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi converting string to key", ex);
            }
        }

        public byte[] Encrypt(byte[] data, byte[] key)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.GenerateIV();
            var iv = aes.IV;

            using var encryptor = aes.CreateEncryptor();
            using var ms = new MemoryStream();
            ms.Write(iv, 0, iv.Length); // prepend IV
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            {
                cs.Write(data, 0, data.Length);
            }
            return ms.ToArray();
        }
        public byte[] Decrypt(byte[] encryptedData, byte[] key)
        {
            try
            {
                using var aes = Aes.Create();
                aes.Key = key;

                int ivLength = aes.BlockSize / 8;
                byte[] iv = new byte[ivLength];
                byte[] cipherText = new byte[encryptedData.Length - ivLength];

                Buffer.BlockCopy(encryptedData, 0, iv, 0, ivLength);
                Buffer.BlockCopy(encryptedData, ivLength, cipherText, 0, cipherText.Length);

                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using var decryptor = aes.CreateDecryptor();
                return decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi decrypt (byte[])", ex);
            }
        }
        public async Task<string> DecryptFileContentAsync(FileUpload file)
        {
            try
            {
                var encryptedBytes = await File.ReadAllBytesAsync(file.Path);
                var encryptedBase64 = Encoding.UTF8.GetString(encryptedBytes);

                var key = StringToKey(file.EncryptedKey); // đã có method trong service
                var decryptedBytes = DecryptFromBase64(encryptedBase64, key);

                return Encoding.UTF8.GetString(decryptedBytes);
            }
            catch
            {
                return null;
            }
        }



    }
}
