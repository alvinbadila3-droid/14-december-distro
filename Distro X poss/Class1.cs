using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Distro_X_poss
{
    public class SwcurityHelper
    {
        public static string HashPassword(string password)
        {
            using(SHA256 sha256 = SHA256.Create())
            {
                Byte[] Bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < Bytes.Length; i++)
                {
                    sb.Append(Bytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

    }
}