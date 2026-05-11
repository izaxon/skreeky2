using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security;
using System.Security.Cryptography;
using System.IO;

namespace Skreeky
{
    internal class Crypto
    {
        /// <summary>
        /// Encrypts a string.
        /// </summary>
        /// <param name="pToEncrypt">String to encrypt.</param>
        /// <param name="sKey">Key to use when encrypting string.</param>
        /// <returns>Encrypted string.</returns>
        public static string Encrypt(string pToEncrypt, string sKey)
        {
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();

            // Put the string into a byte array
            byte[] inputByteArray = Encoding.UTF8.GetBytes(pToEncrypt);

            // Create the crypto objects, with the key, as passed in
            des.Key = ASCIIEncoding.ASCII.GetBytes(sKey);
            des.IV = ASCIIEncoding.ASCII.GetBytes(sKey);
            MemoryStream ms = new MemoryStream();
            CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write);
            // Write the byte array into the crypto stream
            // (It will end up in the memory stream)
            cs.Write(inputByteArray, 0, inputByteArray.Length);
            cs.FlushFinalBlock();

            // Get the data back from the memory stream, and into a string
            StringBuilder ret = new StringBuilder();
            foreach (byte b in ms.ToArray())
            {
                //Format as hex
                ret.AppendFormat("{0:X2}", b);
            }
            return ret.ToString();
        }

        /// <summary>
        /// Descrypts a string.
        /// </summary>
        /// <param name="pToDecrypt">String to decrypt.</param>
        /// <param name="sKey">Decryption string.</param>
        /// <returns>Decrypted (original) string.</returns>
        internal static string Decrypt(string pToDecrypt, string sKey)
        {
            DESCryptoServiceProvider des = new DESCryptoServiceProvider();

            // Put the input string into the byte array
            byte[] inputByteArray = new byte[pToDecrypt.Length / 2];
            for (int x = 0; x < pToDecrypt.Length / 2; x++)
            {
                int i = (Convert.ToInt32(pToDecrypt.Substring(x * 2, 2), 16));
                inputByteArray[x] = (byte)i;
            }

            //Create the crypto objects
            des.Key = ASCIIEncoding.ASCII.GetBytes(sKey);
            des.IV = ASCIIEncoding.ASCII.GetBytes(sKey);
            MemoryStream ms = new MemoryStream();
            CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Write);

            // Flush the data through the crypto stream into the memory stream
            cs.Write(inputByteArray, 0, inputByteArray.Length);
            cs.FlushFinalBlock();

            // Get the decrypted data back from the memory stream
            StringBuilder ret = new StringBuilder();
            char[] chars = Encoding.UTF8.GetChars(ms.ToArray());
            ret.Append(chars);
            /*foreach(byte b in ms.ToArray())
            {
                ret.Append((char)Encoding.UTF8.GetChars(new byte[] { b })[0]);
                ret.Append((char)b);
            }*/
            return ret.ToString();
        }
    }
}
