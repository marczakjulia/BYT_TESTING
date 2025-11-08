namespace TASK_2;

public class Tests
{
        private readonly Calculator calculator1 = new Calculator(6,2,"/");
        [Test]
        public void TestCalculatorDivision()
        {
            Assert.That(calculator1.Calculate(), Is.EqualTo(3).Within(0.001));
        }
        private readonly Calculator calculator2 = new Calculator(12,0,"/");
        [Test]
        public void TestCalculatorDivisionByZero()
        {
            Assert.Throws<DivideByZeroException>(() => calculator2.Calculate());
        }
        private readonly Calculator calculator3 = new Calculator(5,3,"*");
        [Test]
        public void TestCalculatorMultiplication()
        {
            Assert.That(calculator3.Calculate(), Is.EqualTo(15).Within(0.001));
        }
        private readonly Calculator calculator4 = new Calculator(111111,222222,"*");
        [Test]
        public void TestCalculatorMultiplicationBigValues()
        {
            Assert.That(calculator4.Calculate(), Is.EqualTo(24691308642).Within(0.001));
        }

        private readonly Calculator calculator5 = new Calculator(4,12,"+");
        [Test]
        public void TestCalculatorAddition()
        {
            Assert.That(calculator5.Calculate(), Is.EqualTo(16).Within(0.001));
        }
        
        private readonly Calculator calculator6 = new Calculator(777777777777,65335211,"+");
        [Test]
        public void TestCalculatorAdditionBigValues()
        {
            Assert.That(calculator6.Calculate(), Is.EqualTo(777843112988).Within(0.001));
        }
        
        private readonly Calculator calculator7 = new Calculator(22,8,"-");
        [Test]
        public void TestCalculatorSubtraction()
        {
            Assert.That(calculator7.Calculate(), Is.EqualTo(14).Within(0.001));
        }
        
        private readonly Calculator calculator8 = new Calculator(654324,89876,"-");
        [Test]
        public void TestCalculatorSubtractionBigValues()
        {
            Assert.That(calculator8.Calculate(), Is.EqualTo(564448).Within(0.001));
        }

        private readonly Calculator calculator9 = new Calculator(10,11,"-");
        [Test]
        public void TestCalculatorSubtractionNegativeResult()
        {
            Assert.That(calculator9.Calculate(), Is.EqualTo(-1).Within(0.001));
        }
        private readonly Calculator calculator10 = new Calculator(-10,-11,"-");
        [Test]
        public void TestCalculatorSubtractionNegativeValues()
        {
            Assert.That(calculator10.Calculate(), Is.EqualTo(1).Within(0.001));
        }
        private readonly Calculator calculator11 = new Calculator(7,1,"f");
        [Test]
        public void TestCalculatorInvalidOperator()
        {
            Assert.Throws<InvalidOperationException>(() => calculator11.Calculate());
        }
        private readonly Calculator calculator12 = new Calculator(10,-11,"+");
        [Test]
        public void TestCalculatorAdditionNegativeValues()
        {
            Assert.That(calculator12.Calculate(), Is.EqualTo(-1).Within(0.001));
        }
        private readonly Calculator calculator13 = new Calculator(-2,-11,"*");
        [Test]
        public void TestCalculatorMultiplicationBothNegativeValues()
        {
            Assert.That(calculator13.Calculate(), Is.EqualTo(22).Within(0.001));
        }
        private readonly Calculator calculator14 = new Calculator(2,-11,"*");
        [Test]
        public void TestCalculatorMultiplicationOneNegativeValues()
        {
            Assert.That(calculator14.Calculate(), Is.EqualTo(-22).Within(0.001));
        }
        private readonly Calculator calculator15 = new Calculator(-22,11,"/");
        [Test]
        public void TestCalculatorDivisionOneNegativeValues()
        {
            Assert.That(calculator15.Calculate(), Is.EqualTo(-2).Within(0.001));
        }
        private readonly Calculator calculator16 = new Calculator(-22,-11,"/");
        [Test]
        public void TestCalculatorDivisionBothNegativeValues()
        {
            Assert.That(calculator16.Calculate(), Is.EqualTo(2).Within(0.001));
        }
        private readonly Calculator calculator17 = new Calculator(6.2,2.5,"/");
        [Test]
        public void TestCalculatorDivisionFractions()
        {
            Assert.That(calculator17.Calculate(), Is.EqualTo(2.48).Within(0.001));
        }
        private readonly Calculator calculator18 = new Calculator(1,3,"/");
        [Test]
        public void TestCalculatorDivisionFractionsInfinite()
        {
            Assert.That(calculator18.Calculate(), Is.EqualTo(0.3333).Within(0.001));
        }
        private readonly Calculator calculator19 = new Calculator(6.2,2.5,"*");
        [Test]
        public void TestCalculatorMultiplicationFractions()
        {
            Assert.That(calculator19.Calculate(), Is.EqualTo(15.5).Within(0.001));
        }
        private readonly Calculator calculator20 = new Calculator(6.2,2.5,"-");
        [Test]
        public void TestCalculatorSubstractionFractions()
        {
            Assert.That(calculator20.Calculate(), Is.EqualTo(3.7).Within(0.001));
        }
        private readonly Calculator calculator21 = new Calculator(6.2,2.5,"+");
        [Test]
        public void TestCalculatorAdditionFractions()
        {
            Assert.That(calculator21.Calculate(), Is.EqualTo(8.7).Within(0.001));
        }






      
}