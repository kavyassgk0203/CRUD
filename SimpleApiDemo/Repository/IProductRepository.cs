using SimpleApiDemo.Models;

namespace SimpleApiDemo.Repository
{
    public interface IProductRepository
    {
        List<Product> GetProducts();
        void AddProduct(Product product);

        void UpdateProduct(int id, Product product);

        void DeleteProduct(int id);

    }

}
