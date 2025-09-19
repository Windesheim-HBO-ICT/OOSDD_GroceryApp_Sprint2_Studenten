using Grocery.Core.Models;
using System.Collections.Generic;

namespace Grocery.Core.Interfaces.Services
{
    public interface IProductService
    {
        public List<Product> GetAll();

        public Product Add(Product item);

        public Product? Delete(Product item);

        public Product? Get(int id);

        public Product? Update(Product item);

        public List<Product> GetAvailableProducts(List<GroceryListItem> groceryListItems);
    }
}
