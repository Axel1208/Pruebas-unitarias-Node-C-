namespace OrderServiceTests.Interfaces
{
    public interface INotificationService
    {
        void SendConfirmation(int userId, int orderId);
    }
}