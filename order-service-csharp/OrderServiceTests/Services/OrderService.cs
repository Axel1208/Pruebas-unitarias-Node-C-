using OrderServiceTests.Interfaces;
using OrderServiceTests.Errors;
using System;

namespace OrderServiceTests.Services
{
    public class OrderService
    {
        private readonly IInventoryRepository _inventoryRepository;

        private readonly INotificationService _notificationService;

        public OrderService(
            IInventoryRepository inventoryRepository,
            INotificationService notificationService
        )
        {
            _inventoryRepository = inventoryRepository;

            _notificationService = notificationService;
        }

        public object PlaceOrder(
            int userId,
            int productId,
            int quantity
        )
        {
            if (quantity <= 0)
            {
                throw new Exception("Cantidad inválida");
            }

            var stock = _inventoryRepository.GetStock(productId);

            if (stock < quantity)
            {
                throw new InsufficientStockException(
                    "Stock insuficiente"
                );
            }

            _inventoryRepository.DecreaseStock(
                productId,
                quantity
            );

            _notificationService.SendConfirmation(
                userId,
                1
            );

            return new
            {
                orderId = 1,
                userId,
                productId,
                quantity,
                status = "confirmed"
            };
        }
    }
}