using Microsoft.VisualStudio.TestTools.UnitTesting;
using LolCLI_V3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LolCLI_V3.Models.Tests
{
    [TestClass()]
    public class HosTests
    {
        [TestMethod()]
        [DataRow(10, 230)]
        [DataRow(1, 50)]
        [DataRow(5, 130)]
        [DataRow(18, 390)]
        public void ArmorLevelTest(int armor, double expected)
        {
            Hos hos = new Hos("Parzival;a mágányos Hős;Fighter; 530,8;350;30");
            double actual = hos.ArmorLevel(armor);
            Assert.AreEqual(expected, actual);
        }
    }
}