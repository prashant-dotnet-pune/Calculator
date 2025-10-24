namespace CalculatorTests
{
    public class UnitTest1
    {
        [Fact]
        public void Add_Test()

        {
            var  cal = new Cal.Cal();
            var result = cal.Add(2, 3);

            Assert.Equal(5, result);
        }

        [Fact]
        public void Sub_Test()

        {
            var cal = new Cal.Cal();
            var result = cal.Subtract(3, 2);
            Assert.Equal(1, result);

        }
    }
}