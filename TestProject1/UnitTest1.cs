using System.Drawing;

namespace TestProject1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public async Task RectTest()
        {
            Rectangle r = new Rectangle(10, 5);
            Assert.AreEqual(r.Area, 50);
            Assert.AreEqual(r.Perimeter, 30);
        }
        [TestMethod]
        public async Task FigureTest()
        {
            Point p1 = new Point(0, 0);
            Point p2 = new Point(0, 3);
            Point p3 = new Point(4, 0);
            Figure f = new Figure(p1, p2, p3);
            Assert.AreEqual(f.PerimeterCalculator(), 12);
        }
    }
}
