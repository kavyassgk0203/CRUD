using SimpleApiDemo.Models;

namespace SimpleApiDemo.Services
{
    public interface IProductService
    {
        List<Product> GetProducts();
        void AddProduct(Product product);

        void UpdateProduct(int id, Product product);

        void DeleteProduct(int id);


    }


}
