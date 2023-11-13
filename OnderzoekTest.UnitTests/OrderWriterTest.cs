using NSubstitute;
using NUnit.Framework;

namespace OnderzoekTest.UnitTests
{
    internal class OrderWriterTest
    {
        public OrderWriter sut { get; set; }
        public OrderList orderList = Substitute.For<OrderList>();

        [SetUp]
        public void Setup()
        {
            orderList.AddOrder("Coca Cola");
            sut = new OrderWriter(orderList);
        }

        [Test]
        public void WhenGetOrder_ThenReturnFirstOrder()
        {
            // Arrange
            orderList.getFirstOrder().Returns("Coca Cola");

            // Act
            var actual = sut.getOrder();
            // Assert
            Assert.AreEqual("The first order is: Coca Cola", actual);
        }
    }
}
