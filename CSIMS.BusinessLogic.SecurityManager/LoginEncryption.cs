using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CSIMS.BusinessLogic.SecurityManager
{
    public class LoginEncryption
    {
        /// <summary>
        /// Encrypts the given password using SHA256.
        /// </summary>
        /// <param name="password">The password to encrypt.</param>
        /// <returns>The encrypted password as a hexadecimal string.</returns>
        public string EncryptPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
        public string DecryptPassword(string encryptedPassword)
        {
            // Since SHA256 is a one-way hash function, it is not possible to directly decrypt the password.
            // However, you can compare the encrypted password with a newly encrypted password to verify if they match.

            // First, encrypt the provided password using the same method as the EncryptPassword method.
            string decryptedPassword = EncryptPassword(encryptedPassword);

            // Then, you can compare the newly encrypted password with the original encrypted password.
            // If they match, it means the decrypted password is correct.
            if (decryptedPassword == encryptedPassword)
            {
                return decryptedPassword;
            }
            else
            {
                // If the passwords don't match, you can return null or throw an exception to indicate an incorrect password.
                return null;
            }
        }


    }
}
