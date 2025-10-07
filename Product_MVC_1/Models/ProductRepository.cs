namespace Product_MVC_1.Models
{
    public class ProductRepository : IProductRepository
    {
       public static List<Product> products=new List<Product>()
       {
           new Product{Id=1,Name="Book",Price=50},
           new Product{Id=2,Name="Pen",Price=20}
       };

        public IEnumerable<Product> GetAll()
        {
            return products;
        }

        public Product GetById(int id)
        {
            return products.FirstOrDefault(e => e.Id == id);
        }

        public void Add(Product product)
        {
            products.Add(product);
        }

        public void Update(Product product)
        {
            var ext=GetById(product.Id);
            if (ext != null)
            {
                ext.Price = product.Price;
                ext.Name = product.Name;
            }


        }

        public void Delete(int id)
        {
            var p=GetById(id);
            if(p != null)
            {
                products.Remove(p);
            }
        }
    }
}
