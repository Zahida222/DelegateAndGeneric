using GenericDelegate.Exception;
using GenericDelegate.Models;

namespace GenericDelegate.Services
{
   



        public delegate bool FilterDelegate<T>(T obj);

        public class CategoryService : IBaseService<Category>
        {
            public List<Category> _categories = new();


            public List<Category> GetAll()
            {
                return _categories;
            }


            public Category GetById(int id)
            {
                FilterDelegate<Category> filter = x => x.Id == id;

                foreach (var item in _categories)
                {
                    if (filter(item))
                        return item;
                }

                throw new NotFoundException("Kateqoriya tapilmadi");
            }

            public void Delete(int id)
            {

                Category category = GetById(id);
                _categories.Remove(category);

            }

            public List<Category> Search(string text)
            {
                FilterDelegate<Category> filter = x =>
                x.Name != null && x.Name.ToLower().Contains(text.ToLower());

                List<Category> result = new List<Category>();

                foreach (var item in _categories)
                {

                    if (filter(item))
                    {
                        result.Add(item);

                    }
                }

                return result;
            }











        }
    }






