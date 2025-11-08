

using Tut2_s20123;

namespace Tut2_s20123_Tests
{
    public class Tests
    {
        //using the same examples as in Task1_code
        private readonly IShape sphere = new Sphere(5);
        private readonly IShape cylinder = new Cylinder(3, 7);
        private readonly IShape rectangle = new Rectangle(4, 8);
        private readonly IShape cube = new Cube(4);
        //using extra examples 
        private readonly IShape sphere2 = new Sphere(11);
        private readonly IShape cylinder2 = new Cylinder(6, 12);
        private readonly IShape rectangle2 = new Rectangle(6, 15);
        private readonly IShape cube2 = new Cube(10);


        [Test]
        public void TestSphereCalculateArea()
        {
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateArea()
        {
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.496).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateArea()
        {
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(32.000).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateVolume()
        {
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0.000).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateArea()
        {
            Assert.That(cube.CalculateArea(), Is.EqualTo(96.000).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            Assert.That(cube.CalculateVolume(), Is.EqualTo(64.000).Within(0.001));
        }
        [Test]
        public void TestSphereTwoCalculateArea()
        {
            Assert.That(sphere2.CalculateArea(), Is.EqualTo(1520.530).Within(0.001));
        }

        [Test]
        public void TestSphereTwoCalculateVolume()
        {
            Assert.That(sphere2.CalculateVolume(), Is.EqualTo(5575.279).Within(0.001));
        }

        [Test]
        public void TestCylinderTwoCalculateArea()
        {
            Assert.That(cylinder2.CalculateArea(), Is.EqualTo(678.584).Within(0.001));
        }

        [Test]
        public void TestCylinderTwoCalculateVolume()
        {
            Assert.That(cylinder2.CalculateVolume(), Is.EqualTo(1357.168).Within(0.001));
        }

        [Test]
        public void TestRectangleTwoCalculateArea()
        {
            Assert.That(rectangle2.CalculateArea(), Is.EqualTo(90.000).Within(0.001));
        }

        [Test]
        public void TestRectangleTwoCalculateVolume()
        {
            Assert.That(rectangle2.CalculateVolume(), Is.EqualTo(0.000).Within(0.001));
        }

        [Test]
        public void TestCubeTwoCalculateArea()
        {
            Assert.That(cube2.CalculateArea(), Is.EqualTo(600.000).Within(0.001));
        }

        [Test]
        public void TestCubeTwoCalculateVolume()
        {
            Assert.That(cube2.CalculateVolume(), Is.EqualTo(1000.000).Within(0.001));
        }

    }
}