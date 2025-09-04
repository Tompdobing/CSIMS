using CSIMS.BusinessLogic.Validator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.RegularExpressions;

namespace CSIMS.UnitTests
{
    [TestClass]
    public class EntryValidatorTests
    {
        [TestMethod]
        public void IsValidEmail_ValidEmail_ReturnsTrue()
        {
            // Arrange
            string validEmail = "test@example.com";

            // Act
            bool result = EntryValidator.IsValidEmail(validEmail);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValidEmail_InvalidEmail_ReturnsFalse()
        {
            // Arrange
            string invalidEmail = "invalid-email";

            // Act
            bool result = EntryValidator.IsValidEmail(invalidEmail);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidPhone_ValidPhone_ReturnsTrue()
        {
            // Arrange
            string validPhone = "+44 7123 456789";

            // Act
            bool result = EntryValidator.IsValidPhone(validPhone);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValidIban_ValidIban_ReturnsTrue()
        {
            // Arrange
            string validIban = "GB29NWBK60161331926819";

            // Act
            bool result = EntryValidator.IsValidIban(validIban);

            // Assert
            Assert.IsTrue(result);
        }
        
        [TestMethod]
        public void Register_NewPattern_CanBeValidated()
        {
            // Arrange
            string key = "TEST_PATTERN";
            string pattern = "^test\\d+$";
            EntryValidator.Register(key, pattern, RegexOptions.None);
            
            // Act
            bool result = EntryValidator.Validate(key, "test123");
            
            // Assert
            Assert.IsTrue(result);
            
            // Cleanup
            EntryValidator.Unregister(key);
        }
    }
}