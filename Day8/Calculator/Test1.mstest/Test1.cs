using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CalculatorApp;

namespace Test1.mstest
{
    [TestClass]
    public sealed class Test1
    {
        private Calculator calci;

        [TestInitialize]
        public void Setup()
        {
            calci = new Calculator();
        }

        [TestMethod]
        public void Multiplication()
        {
            int result = calci.Multiply(5, 5);
            Assert.AreEqual(25, result);
        }


        [TestMethod]
        public void Divide()
        {
            int result = calci.Division(5, 5);
            Assert.AreEqual(1, result);
        }
    }
}
