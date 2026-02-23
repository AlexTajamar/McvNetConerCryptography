using System.Security.Cryptography;
using System.Text;

namespace McvNetConerCryptography.Helpers
{
    public class HelperCryptography
    {
        public static byte[] EncryptPassword(string password, string salt)
        {
            string content = salt + password + salt;
            SHA512 managed = SHA512.Create();
            byte[] output = Encoding.UTF8.GetBytes(content);
            for (int i = 0; i < 100; i++)
            {
                output = managed.ComputeHash(output);
            }
            managed.Clear();
            return output;
        }
    }
}
