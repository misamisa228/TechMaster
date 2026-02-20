using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TechMaster.Infrastructure.Services
{
    internal class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            byte[] salt;
            byte[] hashedPassword;
            if (password == null || password == "")
            {
                throw new ArgumentNullException("password");
            }
            using (Rfc2898DeriveBytes bytes = new Rfc2898DeriveBytes(password, 0x10, 0x3e8))
            {
                salt = bytes.Salt;
                hashedPassword = bytes.GetBytes(0x20);
            }
            byte[] resultHash = new byte[0x31];
            Buffer.BlockCopy(salt, 0, resultHash, 1, 0x10);
            Buffer.BlockCopy(hashedPassword, 0, resultHash, 0x11, 0x20);
            return Convert.ToBase64String(resultHash);
        }
        /// <summary>
        /// верификация пароля
        /// </summary>
        /// <param name="hashedPassword">пароль из базы</param>
        /// <param name="password">введенный пароль</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static bool VerifyHashedPassword(string hashedPassword, string password)
        {
            byte[] inputPassordHash; //контейнер для хэша введенного пароля
            byte[] truePasswordHash = Convert.FromBase64String(hashedPassword); //хэш соли и пароля из базы
            
            byte[] saltHash = new byte[0x10]; //контейнер для хранения соли
            Buffer.BlockCopy(truePasswordHash, 1, saltHash, 0, 0x10); //копирование соли из базы в контейнер
            byte[] passwordHash = new byte[0x20]; //контейнер для хранения хэша пароля
            Buffer.BlockCopy(truePasswordHash, 0x11, passwordHash, 0, 0x20); //копирование пароля из базы в контейнер
            using (Rfc2898DeriveBytes bytes = new Rfc2898DeriveBytes(password, saltHash, 0x3e8)) //формирование хэша введенного пароля вместе с солью
            {
                inputPassordHash = bytes.GetBytes(0x20); //присвоение результата контейнеру для введенного пароля
            }
            return passwordHash.SequenceEqual(inputPassordHash); //проверка на соответствие хэша введенного пароля и пароля из базы
        }
    }

}
