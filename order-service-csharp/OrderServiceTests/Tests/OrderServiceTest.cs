using Xunit;

using Moq;

using System;

using OrderServiceTests.Services;
using OrderServiceTests.Interfaces;
using OrderServiceTests.Errors;

namespace OrderServiceTests.Tests
{
    public class OrderServiceTests
    {
        [Fact]
        public void PlaceOrder_ValidOrder_DecreasesStockAndSendsNotification()
        {
            var inventoryMock = new Mock<IInventoryRepository>();

            var notificationMock = new Mock<INotificationService>();

            inventoryMock
                .Setup(x => x.GetStock(100))
                .Returns(10);

            var service = new OrderService(
                inventoryMock.Object,
                notificationMock.Object
            );

            service.PlaceOrder(1, 100, 2);

            inventoryMock.Verify(
                x => x.DecreaseStock(100, 2),
                Times.Once
            );

            notificationMock.Verify(
                x => x.SendConfirmation(1, 1),
                Times.Once
            );
        }

        [Fact]
        public void PlaceOrder_InsufficientStock_ThrowsException()
        {
            var inventoryMock = new Mock<IInventoryRepository>();

            var notificationMock = new Mock<INotificationService>();

            inventoryMock
                .Setup(x => x.GetStock(100))
                .Returns(1);

            var service = new OrderService(
                inventoryMock.Object,
                notificationMock.Object
            );

            Assert.Throws<InsufficientStockException>(() =>
            {
                service.PlaceOrder(1, 100, 5);
            });
        }

        [Fact]
        public void PlaceOrder_InvalidQuantity_ThrowsException()
        {
            var inventoryMock = new Mock<IInventoryRepository>();

            var notificationMock = new Mock<INotificationService>();

            var service = new OrderService(
                inventoryMock.Object,
                notificationMock.Object
            );

            Assert.Throws<Exception>(() =>
            {
                service.PlaceOrder(1, 100, 0);
            });
        }

        [Fact]
        public void PlaceOrder_OnSuccess_NotificationServiceCalledOnce()
        {
            var inventoryMock = new Mock<IInventoryRepository>();

            var notificationMock = new Mock<INotificationService>();

            inventoryMock
                .Setup(x => x.GetStock(100))
                .Returns(10);

            var service = new OrderService(
                inventoryMock.Object,
                notificationMock.Object
            );

            service.PlaceOrder(1, 100, 2);

            notificationMock.Verify(
                x => x.SendConfirmation(1, 1),
                Times.Once
            );
        }
    }
}