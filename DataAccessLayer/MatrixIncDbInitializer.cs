using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public static class MatrixIncDbInitializer
    {
        public static void Initialize(MatrixIncDbContext context)
        {
            // Check of er al klanten zijn
            if (context.Customers.Any())
                return;

            var customers = new Customer[]
            {
                new Customer { FirstName = "Sanne", LastName = "de Jong", Address = "Leliestraat 12", City = "Amsterdam", Province = "Noord-Holland", Email = "sanne.dejong@example.com", PhoneNr = "0612345678" },
                new Customer { FirstName = "Daan", LastName = "van Dijk", Address = "Kerkstraat 8", City = "Utrecht", Province = "Utrecht", Email = "daan.vandijk@example.com", PhoneNr = "0687654321" }
            };

            context.Customers.AddRange(customers);
            context.SaveChanges();

            var products = new Product[]
            {
                    new Product { ProductName = "Chance Bucket Creme", Category = "Handtassen", Stock = 10, Quantity = 1, Price = 105.00M, ImageUrl = "/img/Chance Bucket Creme.png" },
                    new Product { ProductName = "Chance Bucket Taupe", Category = "Handtassen", Stock = 8, Quantity = 1, Price = 105.00M, ImageUrl = "/img/Chance Bucket Taupe.png" },
                    new Product { ProductName = "Lyla Tubular Black", Category = "Schoudertassen", Stock = 12, Quantity = 1, Price = 280.00M, ImageUrl = "/img/Lyla Tubular Black.png" },
                    new Product { ProductName = "Lyla Tubular Brown", Category = "Schoudertassen", Stock = 7, Quantity = 1, Price = 280.00M, ImageUrl = "/img/Lyla Tubular Brown.png" },
                    new Product { ProductName = "Lyla Tubular Taupe", Category = "Schoudertassen", Stock = 9, Quantity = 1, Price = 280.00M, ImageUrl = "/img/Lyla Tubular Taupe.png" },
                    new Product { ProductName = "Mini Behn Black", Category = "Handtassen", Stock = 6, Quantity = 1, Price = 350.00M, ImageUrl = "/img/Mini Behn Black.png" },
                    new Product { ProductName = "Mini Behn Creme", Category = "Handtassen", Stock = 5, Quantity = 1, Price = 350.00M, ImageUrl = "/img/Mini Behn Creme.png" }
            };
            context.Products.AddRange(products);
            context.SaveChanges();

            var klant1 = context.Customers.First();
            var orders = new Order[]
            {
            new Order { CustomerId = klant1.ID, ProductName = "Mini Behn Black", Quantity = 2, Address = klant1.Address, Price = 700.00M, Date = DateTime.Now.AddDays(-2) },
            new Order { CustomerId = klant1.ID, ProductName = "Lyla Tubular Taupe", Quantity = 1, Address = klant1.Address, Price = 280.00M, Date = DateTime.Now.AddDays(-5) }
            };

            context.Orders.AddRange(orders);
            context.SaveChanges();
        }
    }
}
