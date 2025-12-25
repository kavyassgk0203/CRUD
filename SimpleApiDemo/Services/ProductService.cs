using SimpleApiDemo.Models;
using SimpleApiDemo.Repository;

namespace SimpleApiDemo.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public List<Product> GetProducts()
        {
            return _productRepository.GetProducts();
        }

        public void AddProduct(Product product)
        {
            _productRepository.AddProduct(product);
        }

        public void UpdateProduct(int id, Product product)
        {
            _productRepository.UpdateProduct(id, product);
        }

        public void DeleteProduct(int id)
        {
            _productRepository.DeleteProduct(id);
        }


    }
}