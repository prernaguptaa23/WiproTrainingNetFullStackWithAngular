using Microsoft.VisualStudio.TestTools.UnitTesting;
using EmailValidation;

namespace Email.MSTestProject
{
    [TestClass]
    internal sealed class Test1
    {
        private EmailValidator validator;

        [TestInitialize]
        public void testInitialize()
        {
            validator = new EmailValidator();
        }
        [TestMethod]
        public void FalseEmail()
        {
            string input = "Invalid_email.com";
            bool result = validator.IsEmailValid(input);
            Assert.IsFalse(result); //checking for invalid email value
        }

        [TestMethod]
        public void TrueEmail()
        {
            string input = "Valid@example.com";
            bool result = validator.IsEmailValid(input);
            Assert.IsTrue(result); //checking for valid email value
        }

    }
}
