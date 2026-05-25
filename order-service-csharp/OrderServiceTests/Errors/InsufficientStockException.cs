using System;

namespace OrderServiceTests.Errors
{
    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message)
            : base(message)
        {

        }
    }
}