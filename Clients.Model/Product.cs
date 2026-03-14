using Clients.Model;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Products.Model
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [MinLength(2, ErrorMessage = "Product name must be at least 2 characters long")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Product name must contain only English letters or digits")]
        public string? Name { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(1 , double.MaxValue,ErrorMessage = "Price must be a positive number")]
        public double Price { get; set; }



        public Category? Category { get; set; } = new Category();
        public Company? Company { get; set; } = new Company();

        public string? Picture { get; set; }

        public Product() { }

        public Product(int id, string name, Category category, Company company, double price, string description, string? picture)
        {
            Id = id;
            Name = name;
            Category = category;
            Company = company;
            Price = price;
            Description = description;
            Picture = picture;
        }

    }
}
