namespace Product_MVC_1.Models
{
    public interface IProductRepository
    {
        public IEnumerable<Product> GetAll();
        public void Add(Product product);
        public Product GetById(int id);
        public void Update(Product product);
        public void Delete(int id);


    }
}
