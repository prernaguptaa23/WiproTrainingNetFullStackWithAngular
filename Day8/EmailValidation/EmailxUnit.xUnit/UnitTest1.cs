using EmailValidation;
using Xunit;

namespace EmailxUnit.xUnit
{
    public class UnitTest1
    {
        private readonly EmailValidator validator;

        public UnitTest1()
        {
            validator = new EmailValidator();  
        }

        [Fact]
        public void InvalidEmail()
        {
            string input = "no-at=symbol.com";
            bool result = validator.IsEmailValid(input);
            Assert.False(result);
        }

        [Fact]
        public void ValidEmail()
        {
            string input = "test@example.com";
            bool result = validator.IsEmailValid(input);
            Assert.True(result);
        }
    }
}
