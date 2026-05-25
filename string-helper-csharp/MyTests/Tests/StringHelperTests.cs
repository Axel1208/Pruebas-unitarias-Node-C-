using Xunit;
using MyTests.Helpers;
using System;

namespace MyTests.Tests
{
    public class StringHelperTests
    {
        private readonly StringHelper _helper;

        public StringHelperTests()
        {
            _helper = new StringHelper();
        }

        [Fact]
        public void Truncate_ReturnsOriginal_WhenTextIsShort()
        {
            var result = _helper.Truncate("Hola", 10);

            Assert.Equal("Hola", result);
        }

        [Fact]
        public void Truncate_CutsTextCorrectly()
        {
            var result = _helper.Truncate("Hola Mundo", 4);

            Assert.Equal("Hola...", result);
        }

        [Fact]
        public void Truncate_ThrowsException_WhenMaxLengthIsZero()
        {
            Assert.Throws<ArgumentException>(() =>
            {
                _helper.Truncate("Hola", 0);
            });
        }

        [Fact]
        public void ToSlug_ConvertsCorrectly()
        {
            var result = _helper.ToSlug("Hola Mundo");

            Assert.Equal("hola-mundo", result);
        }

        [Fact]
        public void CountWords_CountsCorrectly()
        {
            var result = _helper.CountWords("Hola mundo feliz");

            Assert.Equal(3, result);
        }

        [Fact]
        public void CountWords_ReturnsZero_WhenEmpty()
        {
            var result = _helper.CountWords("     ");

            Assert.Equal(0, result);
        }
    }
}