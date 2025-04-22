using CSIMS.BusinessLogic.DataLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;

namespace CSIMS.UnitTestAdmissions   
{
    [TestClass]
    public class AdmissionsValidationsTests
    {
        [TestMethod]
        public void IsValidUKPostcode_ValidPostcode_ReturnsTrue()
        {
            // Arrange
            string validPostcode = "CW2 8LS";

            // Act
            bool result = AdmissionsValidations.IsValidUKPostcode(validPostcode);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValidUKPostcode_InvalidPostcode_ReturnsFalse()
        {
            // Arrange
            string invalidPostcode = "INVALID";

            // Act
            bool result = AdmissionsValidations.IsValidUKPostcode(invalidPostcode);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidUKPostcode_Timeout_ReturnsFalse()
        {
            // Arrange
            string longRunningInput = new string('A', 1000000); // Simulate a long input

            // Act
            bool result = AdmissionsValidations.IsValidUKPostcode(longRunningInput);

            // Assert
            Assert.IsFalse(result);
        }
    }
}
