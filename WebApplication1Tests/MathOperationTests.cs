using Microsoft.VisualStudio.TestTools.UnitTesting;
using WebApplication1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApplication1.Tests
{
    [TestClass()]
    public class MathOperationTests
    {
        [TestMethod()]
        public void AddTest()
        {
            double d1 , d2 ;
            d1 = 10;
            d2 = 10;
            MathOperation operation = new MathOperation();
            double res = operation.Add(d1 , d2);
            Assert.AreEqual(res, 20);
        }

        [TestMethod()]
        public void SubtractTest()
        {
            double d1, d2;
            d1 = 10;
            d2 = 10;
            MathOperation operation = new MathOperation();
            double res = operation.Subtract(d1, d2);
            Assert.AreEqual(res, 0);
        }

        [TestMethod()]
        public void DivideTest()
        {
            double d1, d2;
            d1 = 10;
            d2 = 5;
            MathOperation operation = new MathOperation();
            double res = operation.Divide(d1, d2);
            Assert.AreEqual(res, 2);
        }

        [TestMethod()]
        public void MultiplyTest()
        {
            double d1, d2;
            d1 = 10;
            d2 = 10;
            MathOperation operation = new MathOperation();
            double res = operation.Multiply(d1, d2);
            Assert.AreEqual(res, 100);
        }
    }
}