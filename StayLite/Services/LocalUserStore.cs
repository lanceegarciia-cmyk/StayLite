using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace StayLite
{
    public class LocalUserStore
    {
        private readonly string _userFilePath;

        public LocalUserStore()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "StayLite");

            Directory.CreateDirectory(folder);
            _userFilePath = Path.Combine(folder, "users.dat");
        }

        public bool HasUsers
        {
            get { return File.Exists(_userFilePath) && new FileInfo(_userFilePath).Length > 0; }
        }

        public bool CreateUser(string username, string password)
        {
            if (UsernameExists(username))
            {
                return false;
            }

            File.AppendAllText(_userFilePath, username + "|" + HashPassword(password) + Environment.NewLine);
            return true;
        }

        public bool ValidateUser(string username, string password)
        {
            if (!File.Exists(_userFilePath))
            {
                return false;
            }

            string expectedHash = HashPassword(password);

            foreach (string line in File.ReadAllLines(_userFilePath))
            {
                string[] parts = line.Split('|');
                bool usernameMatches = parts.Length == 2 &&
                                       parts[0].Equals(username, StringComparison.OrdinalIgnoreCase);

                if (usernameMatches && parts[1] == expectedHash)
                {
                    return true;
                }
            }

            return false;
        }

        private bool UsernameExists(string username)
        {
            if (!File.Exists(_userFilePath))
            {
                return false;
            }

            foreach (string line in File.ReadAllLines(_userFilePath))
            {
                string[] parts = line.Split('|');

                if (parts.Length > 0 && parts[0].Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
