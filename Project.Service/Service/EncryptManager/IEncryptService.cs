using Project.Data.Entity;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.EncryptManager
{
    public interface IEncryptService
    {
        byte[] GenerateKey();
        string EncryptToBase64(byte[] content, byte[] key);
        byte[] DecryptFromBase64(string encryptedContent, byte[] key);
        string KeyToString(byte[] key);
        byte[] StringToKey(string keyStr);
        byte[] Encrypt(byte[] data, byte[] key);
        byte[] Decrypt(byte[] encryptedData, byte[] key);
        Task<string> DecryptFileContentAsync(FileUpload file);
    }
}
