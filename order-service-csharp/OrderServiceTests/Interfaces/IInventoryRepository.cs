namespace OrderServiceTests.Interfaces
{
    public interface IInventoryRepository
    {
        int GetStock(int productId);

        void DecreaseStock(int productId, int quantity);
    }
}