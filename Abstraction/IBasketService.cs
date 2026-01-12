using Faskart.Models;

namespace Faskart.Abstraction
{
    public interface IBasketService
    {
        Task<List<BasketItem>> GetBasketItemsAsync();
    }
}
