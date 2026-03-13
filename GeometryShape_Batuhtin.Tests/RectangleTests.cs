using Xunit;
using GeometryShape_Batuhtin;

namespace GeometryShape_Batuhtin.Tests
{
    public class RectangleTests
    {
        [Fact]
        public void Rectangle_Area_Test()
        {
            var rect = new Rectangle(4, 5);
            Assert.Equal(20, rect.Area());
        }

        [Fact]
        public void Rectangle_Perimeter_Test()
        {
            var rect = new Rectangle(4, 5);
            Assert.Equal(18, rect.Perimeter());
        }

        [Fact]
        public void Rectangle_INvalid_Data()
        {
            Assert.Throws<ArgumentException>(() => new Rectangle(-2, 5));
        }
    }
}