using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class Email
{
    private static string key = "flowtrisphil4490"; // A mesma chave usada para criptografar

    public static string DecryptFile(string filePath)
    {
        byte[] encryptedJson = File.ReadAllBytes(filePath);
        string decryptedJson = DecryptStringFromBytes_Aes(encryptedJson, key);
        Debug.Log("Arquivo JSON descriptografado com sucesso.");
        return decryptedJson;
    }

    static string DecryptStringFromBytes_Aes(byte[] cipherText, string keyString)
    {
        byte[] key = Encoding.UTF8.GetBytes(keyString.PadRight(32)); // A chave precisa ter 32 bytes para AES-256
        using (Aes aesAlg = Aes.Create())
        {
            byte[] iv = new byte[aesAlg.BlockSize / 8];
            Array.Copy(cipherText, iv, iv.Length);

            ICryptoTransform decryptor = aesAlg.CreateDecryptor(key, iv);
            using (MemoryStream msDecrypt = new MemoryStream(cipherText, iv.Length, cipherText.Length - iv.Length))
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
        }
    }
}

