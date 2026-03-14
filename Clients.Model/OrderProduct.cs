using Products.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class OrderProduct
    {
        public int Id { get; set; }
        public Order Order { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }

        public OrderProduct( Order order, Product product, double price, int quantity)
        {
            Order = order;
            Product = product;
            Quantity = quantity;
            Price = price;
        }

        public OrderProduct() { }
    }

}
