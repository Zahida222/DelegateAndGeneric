using GenericDelegate;
using GenericDelegate.Exception;
using GenericDelegate.Models;
using GenericDelegate.Services;
using GenericDelegate.Services.GenericDelegate.Services;




public class Program
{
    static void Main(string[] args)
    {
        IBaseService<Category> categoryService = new CategoryService();
        IBaseService<Product> productService = new ProductService();


        categoryService.GetAll().Add(new Category { Id = 1, Name = "Yemek", CreatedDate = DateTime.Now });
        categoryService.GetAll().Add(new Category { Id = 2, Name = "Icki", CreatedDate = DateTime.Now });
        categoryService.GetAll().Add(new Category { Id = 3, Name = "Cay", CreatedDate = DateTime.Now });
        categoryService.GetAll().Add(new Category { Id = 4, Name = "Qelyanalti", CreatedDate = DateTime.Now });

        productService.GetAll().Add(new Product { Id = 1, Name = "Paltar", Color = "Qara", Weight = 200, Description = "T-shirt", Price = 15, CreatedDate = DateTime.Now });
        productService.GetAll().Add(new Product { Id = 2, Name = "Masin", Color = "Mavi", Weight = 2, Description = "Mercedes", Price = 16000, CreatedDate = DateTime.Now });
        productService.GetAll().Add(new Product { Id = 3, Name = "Komputer", Color = "Boz", Weight = 2, Description = "Hp markali", Price = 2600, CreatedDate = DateTime.Now });
        productService.GetAll().Add(new Product { Id = 4, Name = "Telefon", Color = "Ag", Weight = 216, Description = "Iphone markali", Price = 1800, CreatedDate = DateTime.Now });



        string categoryName = "Yemek";
        Console.WriteLine($"axtarilan kateqoriya: {categoryName}");
        foreach (var c in categoryService.Search(" Y "))
            Console.WriteLine(c.Name);
        Console.WriteLine();


        string productColor = "Qara";
        Console.WriteLine($"Axtarilan product: {productColor}");
        foreach (var p in productService.Search("Q "))
            Console.WriteLine(p.Color);
        Console.WriteLine();

        int searchId = 2;
        Console.WriteLine($"ID si {searchId} olan kateqoriyanın adi:");
        try
        {
            var ct = categoryService.GetById(searchId);
            Console.WriteLine(ct.Name);
        }
        catch (NotFoundException ex)
        {
            Console.WriteLine( ex.Message);
        }
        Console.WriteLine();

        int deleteId = 1;
        Console.WriteLine($"ID si {deleteId} olan product silinir");
        productService.Delete(deleteId);


        Console.WriteLine("Silinmeden sonraki siyahi:");
        foreach (var p in productService.GetAll())
            Console.WriteLine(p.Color);
    }
}







