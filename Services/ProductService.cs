using GenericDelegate.Exception;
using GenericDelegate.Models;


namespace GenericDelegate.Services
{



    namespace GenericDelegate.Services
    {


        public class ProductService : IBaseService<Product>
        {
            private List<Product> _products = new List<Product>();

            public List<Product> GetAll()
            {
                return _products;
            }

            public Product GetById(int id)
            {
                FilterDelegate<Product> filter = x => x.Id == id;

                foreach (var item in _products)
                {
                    if (filter(item))
                        return item;
                }

                throw new NotFoundException("Product tapilmadi");
            }

            public void Delete(int id)
            {
                Product product = GetById(id);
                _products.Remove(product);
            }

            public List<Product> Search(string text)
            {
                FilterDelegate<Product> filter = x =>
                    x.Color != null && x.Color.ToLower().Contains(text.ToLower());

                List<Product> result = new List<Product>();

                foreach (var item in _products)
                {
                    if (filter(item))
                        result.Add(item);
                }

                return result;
            }
        }
    }





}

