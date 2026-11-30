using Microsoft.VisualStudio.TestTools.UnitTesting;
using Zadanie_3_28_11_2026;
using static Zadanie_3_28_11_2026.Program;
namespace Test_zadanie_3_28_11_2026
{
    [TestClass]
    public class CheckePrimeTests
    {
        [TestMethod]
        [DataRow(-5, false)] //Liczba ujemna
        [DataRow(0, false)] // Zero
        [DataRow(1, false)] // Jedynka nie jest liczbą pierwszą
        [DataRow(2, true)] // Najmniejsza liczba pierwsza
        [DataRow(3, true)] // Liczba pierwsza
        [DataRow(4, false)] // Liczba złożonaparzysta
        [DataRow(9, false)] // Liczba złożona nieparzysta (3 * 3)
        [DataRow(13, true)] // Liczba parzysta
        [DataRow(25, false)] // Liczba złożona nieparzysta
        public void CheckePrimeNumberIsCorect(int number, bool expected)
        {
            //=== 2.ACT (Działanie) ===
            PrimeChecker checker = new PrimeChecker();
            bool result = checker.IsPrime(number);

            //=== 3.ASSERT (Asercja) ===
            Assert.AreEqual(expected, result);
        }
        public void TestMethod1()
        {
        }
    }
}

