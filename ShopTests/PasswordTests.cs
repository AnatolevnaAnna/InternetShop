using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Security.Cryptography;
using System.Text;

namespace ShopTests
{
    [TestClass]
    public class PasswordTests
    {
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        [TestMethod]
        public void HashPassword_ReturnsSameHashForSameInput()
        {
            // Arrange
            string password = "12345";

            // Act
            string hash1 = HashPassword(password);
            string hash2 = HashPassword(password);

            // Assert
            Assert.AreEqual(hash1, hash2);
        }

        [TestMethod]
        public void HashPassword_ReturnsDifferentHashForDifferentInput()
        {
            // Arrange
            string password1 = "12345";
            string password2 = "54321";

            // Act
            string hash1 = HashPassword(password1);
            string hash2 = HashPassword(password2);

            // Assert
            Assert.AreNotEqual(hash1, hash2);
        }

        [TestMethod]
        public void HashPassword_IsNotNullOrEmpty()
        {
            // Arrange
            string password = "admin123";

            // Act
            string hash = HashPassword(password);

            // Assert
            Assert.IsNotNull(hash);
            Assert.IsTrue(hash.Length > 0);
        }
    }
}