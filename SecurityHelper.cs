using System;
using System.Security.Cryptography;
using System.Text;

namespace PGHostelLocator
{
    public static class SecurityHelper
    {
        public static string HashPassword(string plainPassword)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainPassword));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}