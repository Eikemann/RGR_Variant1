using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Stroka.Core;

namespace StrokaTests
{
    [TestClass]
    public class Tests
    {
        // ТЕСТЫ КОНСТРУКТОРА

        // Проверяем создание объекта с обычной строкой
        [TestMethod]
        public void Constructor_WithValidString_CreatesObject()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("Привет");

            Assert.IsNotNull(stroka);
        }

        // Проверяем, что конструктор выбрасывает исключение если вместо строки передан null
        [TestMethod]
        public void Constructor_WithNull_ThrowsException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new Stroka.Core.Stroka(null));
        }

        // ТЕСТЫ МЕТОДА CountChar()

        // Проверяем подсчёт повторяющегося символа
        [TestMethod]
        public void CountChar_WithRepeatedSymbol_ReturnsCorrectCount()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("абракадабра");

            int result = stroka.CountChar('а');

            Assert.AreEqual(5, result);
        }

        // Проверяем подсчёт символа, который отсутствует в строке
        [TestMethod]
        public void CountChar_WithMissingSymbol_ReturnsZero()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("Привет");

            int result = stroka.CountChar('я');

            Assert.AreEqual(0, result);
        }

        // Проверяем, что метод учитывает регистр символов
        [TestMethod]
        public void CountChar_IsCaseSensitive()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("АаАа");

            int result = stroka.CountChar('а');

            Assert.AreEqual(2, result);
        }

        // Проверяем работу метода с пустой строкой
        [TestMethod]
        public void CountChar_WithEmptyString_ReturnsZero()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("");

            int result = stroka.CountChar('а');

            Assert.AreEqual(0, result);
        }

        // ТЕСТЫ МЕТОДА ReverseParts()

        // Проверяем разворот обеих частей строки
        [TestMethod]
        public void ReverseParts_WithValidBorder_ReturnsCorrectString()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("abcdef");

            string result = stroka.ReverseParts(2);

            Assert.AreEqual("cbafed", result);
        }

        // Проверяем, что граница находится в начале строки
        [TestMethod]
        public void ReverseParts_WithFirstBorder_ReturnsCorrectString()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("abcdef");

            string result = stroka.ReverseParts(0);

            Assert.AreEqual("afedcb", result);
        }

        // Проверяем, что граница находится на последнем символе
        [TestMethod]
        public void ReverseParts_WithLastBorder_ReturnsReversedString()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("abcdef");

            string result = stroka.ReverseParts(5);

            Assert.AreEqual("fedcba", result);
        }

        // Проверяем отрицательное значение границы
        [TestMethod]
        public void ReverseParts_WithNegativeBorder_ThrowsException()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("abcdef");

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => stroka.ReverseParts(-1));
        }

        // Проверяем границу, выходящую за пределы строки
        [TestMethod]
        public void ReverseParts_WithBorderOutOfRange_ThrowsException()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("abcdef");

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => stroka.ReverseParts(6));
        }

        // Проверяем работу метода с пустой строкой
        [TestMethod]
        public void ReverseParts_WithEmptyString_ThrowsException()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("");

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => stroka.ReverseParts(0));
        }

        // ТЕСТЫ МЕТОДА CountVowels()

        // Проверяем подсчёт гласных букв в обычной строке
        [TestMethod]
        public void CountVowels_WithRussianText_ReturnsCorrectCount()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("Привет, мир!");

            int result = stroka.CountVowels();

            Assert.AreEqual(3, result);
        }

        // Проверяем подсчёт заглавных и строчных гласных
        [TestMethod]
        public void CountVowels_WithUpperAndLowerCase_ReturnsCorrectCount()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("АаЕеЁё");

            int result = stroka.CountVowels();

            Assert.AreEqual(6, result);
        }

        // Проверяем строку, в которой нет гласных
        [TestMethod]
        public void CountVowels_WithoutVowels_ReturnsZero()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("бвгджз");

            int result = stroka.CountVowels();

            Assert.AreEqual(0, result);
        }

        // Проверяем работу метода с пустой строкой
        [TestMethod]
        public void CountVowels_WithEmptyString_ReturnsZero()
        {
            Stroka.Core.Stroka stroka = new Stroka.Core.Stroka("");

            int result = stroka.CountVowels();

            Assert.AreEqual(0, result);
        }
    }
}
